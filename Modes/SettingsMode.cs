using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;

namespace Prunel
{
    /// <summary>
    /// SETTINGS MODE.
    ///
    /// Entry: "Settings" button of the menu bar.
    ///
    /// Display: the SettingsWindow window, full screen, black background (see that file for
    /// the layout). The overlay is emptied: nothing is drawn on it during this mode.
    ///
    /// The gaze: this mode links the gaze to the window.
    ///   - on each tick, the gaze position (screen pixels) is converted to a position on the
    ///     1920 × 1080 page of the window, then given to a ButtonAimer, the same as for the
    ///     menu and the action choice;
    ///   - a target looked at for [ActivationDelay] activates;
    ///   - REPEAT: if the gaze stays on "−" or "+", the value
    ///     keeps changing, by one step every [RepeatDelay] seconds. The other targets (tabs,
    ///     No / Yes...) only activate once: the gaze must leave the target to activate it again;
    ///   - a small gray circle (50 px) shows where the gaze is.
    ///
    /// The "Configure icons" button of the "Icons" tab opens the icon configuration
    /// screen (IconConfigMode), which comes back here, on this tab.
    ///
    /// The "My words" button of the "Prediction" tab opens the list of the words added
    /// to the keyboard (KeyboardListMode), which comes back here, on this tab. From the list,
    /// "Add a word" and "Fix" come back here with the word page open (ForWord): the gaze
    /// keyboard types the word, "Save" or "Cancel" go back to the list (issue #163).
    ///
    /// "Tools" tab (buttons moved from the menu bar):
    ///   - "Calibration" starts the eyetracker tool then switches to calibration mode (which
    ///     returns to movement mode when the tool closes). If starting fails, we stay here and
    ///     the message is shown in the tab;
    ///   - "Diagnostic" returns to movement mode and opens the Diagnostic window.
    ///
    /// Profiles: "Profiles" tab. "Load a profile" opens the list of profiles
    /// (KeyboardListMode, kind Profiles), which comes back here with the chosen profile: the
    /// window then asks for confirmation. "Yes": LoadProfile (below) applies the profile, then
    /// the keyboard reloads its layout (the language may have changed).
    /// "Save the current settings" opens the profile NAME page: this
    /// mode then shows the gaze keyboard (GazeKeyboard.ShowForInput) and gives it the gaze when
    /// the gaze is on it; elsewhere, the window's targets react as usual. The keys go to the
    /// window's text box, which has the keyboard focus.
    ///
    /// Exit: "Back" button (in the middle of the right edge) or the caregiver's Escape key,
    /// to movement mode. The bottom menu does not open here (Mode.MenuAllowed stays
    /// "no").
    ///
    /// Each change is applied at once (AppSettings.Current) and saved in settings.json.
    /// </summary>
    internal sealed class SettingsMode : Mode
    {
        /// <summary>Repeat interval on "−" and "+", in seconds.</summary>
        private const double RepeatDelay = 0.4;

        // The tab shown when opening (0 = the first).
        private readonly int _startTab;

        // The profile chosen in the list, to confirm when opening (or null).
        private readonly FoundProfile _profileToConfirm;

        // Coming from the "My words" list (issue #163): open the word page at once, to add a
        // word (_wordPage with _oldWord null) or to fix _oldWord.
        private readonly bool _wordPage;
        private readonly string _oldWord;

        // Coming back from the list of the exported dictionaries (issue #164): a message to
        // show (after "Merge"), or a dictionary to confirm for "Replace" (or null).
        private string _startMessage;
        private FoundDictionary _dictionaryToReplace;

        private SettingsWindow _window;
        private ButtonAimer _aimer;

        // Version of the page seen at the previous tick: if it changes, the targets changed.
        private int _version = -1;

        // The target being repeated ("−" or "+"), or -1.
        private int _repeatedTarget = -1;

        // The small gaze circle: smoothed position, in screen pixels.
        private readonly Smoother _smoothed = new Smoother();
        private bool _circlePlaced;

        /// <summary>
        /// Opens the settings on tab number "tab" (the first one if not given).
        /// "profileToConfirm" = profile chosen in the list of profiles; the page then opens on
        /// the question "Load profile ...?".
        /// </summary>
        public SettingsMode(int tab = 0, FoundProfile profileToConfirm = null)
        {
            _startTab = tab;
            _profileToConfirm = profileToConfirm;
        }

        /// <summary>
        /// "My words" list (issue #163): opens the settings on the "Prediction" tab, with the
        /// word page and the gaze keyboard: an empty box to add a word (oldWord null), or the
        /// word to fix. Saving or cancelling goes back to the list.
        /// </summary>
        public static SettingsMode ForWord(string oldWord)
        {
            return new SettingsMode(SettingsCatalog.PredictionTabIndex, null, true, oldWord);
        }

        /// <summary>
        /// Back from the list of the exported dictionaries (issue #164), on the "Prediction"
        /// tab: with the message of a merge, or with the question "Replace My words with …?"
        /// for the chosen dictionary. Both null: back without a choice.
        /// </summary>
        public static SettingsMode ForDictionary(string message, FoundDictionary toReplace)
        {
            SettingsMode mode = new SettingsMode(SettingsCatalog.PredictionTabIndex);
            mode._startMessage = message;
            mode._dictionaryToReplace = toReplace;
            return mode;
        }

        private SettingsMode(int tab, FoundProfile profileToConfirm, bool wordPage, string oldWord)
            : this(tab, profileToConfirm)
        {
            _wordPage = wordPage;
            _oldWord = oldWord;
        }

        public override string Name
        {
            get { return "Settings"; }
        }

        public override void Enter(GazeState gaze)
        {
            // Nothing on the overlay during this mode: everything is in the window.
            Manager.Layer.HideAll();

            // The window is stored in _window ONLY when everything is ready (aimer included):
            // Update does nothing as long as _window is empty (otherwise a tick
            // arriving during Show finds an empty aimer).
            SettingsWindow window = new SettingsWindow(_startTab, _profileToConfirm);
            window.BackRequested += Back;
            window.IconConfigRequested += OpenIconConfig;
            window.CalibrationRequested += LaunchCalibration;
            window.DiagnosticRequested += OpenDiagnostic;
            window.LinkRequested += OpenLink;
            window.QuitRequested += QuitPrunel;
            window.MyWordsRequested += OpenMyWords;
            window.ProfileListRequested += OpenProfileList;
            window.ProfileLoadRequested += LoadProfile;
            window.NamingStarted += ShowKeyboard;
            window.NamingEnded += HideKeyboard;
            window.WordSaveRequested += SaveWord;
            window.WordPageClosed += BackToMyWords;
            window.DictionaryExportRequested += ExportDictionary;
            window.DictionaryListRequested += OpenDictionaryList;
            window.DictionaryReplaceRequested += ReplaceDictionary;
            _aimer = new ButtonAimer(window.Targets);
            _version = -1;
            _repeatedTarget = -1;

            window.Show();
            // Activate: the window takes the keyboard, so that the caregiver can type a value.
            // (Windows may refuse it if another program is in the foreground; a click of the
            // caregiver in the window is then enough.)
            window.Activate();
            _window = window;
            if (_wordPage)
            {
                window.StartWordPage(_oldWord);
            }
            else if (_dictionaryToReplace != null)
            {
                window.AskReplaceDictionary(_dictionaryToReplace);
            }
            else if (_startMessage != null)
            {
                window.ShowMessage(_startMessage);
            }

            _circlePlaced = gaze.OnScreen;
            if (_circlePlaced)
            {
                _smoothed.Place(gaze.X, gaze.Y);
            }
        }

        public override void Update(GazeState gaze)
        {
            if (_window == null || _aimer == null)
            {
                return;
            }
            AppSettings p = AppSettings.Current;

            // 1. Has the page been rebuilt (new tab, confirmation...)? The aimer starts again
            //    from zero, and the target under the gaze does not activate until the gaze has
            //    left it (as in the menu).
            if (_window.Version != _version)
            {
                _version = _window.Version;
                _aimer.ResetAndBlock();
                _repeatedTarget = -1;
            }

            // 2. The gaze, converted to page coordinates. GazeState is a "struct": onPage is a
            //    copy, X and Y can be changed without touching the original.
            //    Profile name page: when the gaze is on the gaze keyboard, the keys react and
            //    the window's targets do not (the gaze is sent far away from them).
            GazeKeyboard keyboard = Manager.Keyboard;
            bool onKeyboard = gaze.OnScreen && keyboard.Contains(gaze.X, gaze.Y);
            bool keyboardShown = keyboard.Visible;
            keyboard.Update(gaze);
            if (keyboardShown && !keyboard.Visible)
            {
                // Its "Close" button was looked at: the name page takes the whole height
                // again (the name can still be typed with a real keyboard).
                _window.SetKeyboardZone(0, 0);
                return;
            }
            GazeState onPage = gaze;
            if (onKeyboard)
            {
                onPage.X = -10000;
                onPage.Y = -10000;
            }
            else if (gaze.Available)
            {
                Point point = _window.ToPage(gaze.X, gaze.Y);
                onPage.X = point.X;
                onPage.Y = point.Y;
            }

            // 3. The targets. During a repeat, the delay is shorter.
            double delay = (_repeatedTarget >= 0 && _aimer.Aimed == _repeatedTarget) ? RepeatDelay : p.ActivationDelay;
            int active = _aimer.Update(onPage, delay, false);
            if (_aimer.Aimed != _repeatedTarget)
            {
                _repeatedTarget = -1;   // the gaze left "−" or "+": end of the repeat
            }

            if (active >= 0)
            {
                if (_window.RepeatableTarget(active))
                {
                    _repeatedTarget = active;
                }
                else
                {
                    _aimer.BlockUntilExit();
                }

                _window.Activate(active);
                if (Manager.CurrentMode != this)
                {
                    return;   // "Back": the mode has already changed
                }
            }

            // 4. The small gaze circle. Gaze off screen: it stays at the edge and slides along
            //    it (GazeState.XScreen). Gaze lost: it stays where it is.
            if (gaze.Available)
            {
                if (!_circlePlaced)
                {
                    _smoothed.Place(gaze.XScreen, gaze.YScreen);
                    _circlePlaced = true;
                }
                _smoothed.Follow(gaze.XScreen, gaze.YScreen, gaze.NowMs);
                _window.PlaceGazeDot(_window.ToPage(_smoothed.X, _smoothed.Y));
            }
        }

        public override void Quit()
        {
            if (_window != null)
            {
                SettingsWindow window = _window;
                _window = null;
                window.BackRequested -= Back;
                window.IconConfigRequested -= OpenIconConfig;
                window.CalibrationRequested -= LaunchCalibration;
                window.DiagnosticRequested -= OpenDiagnostic;
                window.LinkRequested -= OpenLink;
                window.QuitRequested -= QuitPrunel;
                window.MyWordsRequested -= OpenMyWords;
                window.ProfileListRequested -= OpenProfileList;
                window.ProfileLoadRequested -= LoadProfile;
                window.NamingStarted -= ShowKeyboard;
                window.NamingEnded -= HideKeyboard;
                window.WordSaveRequested -= SaveWord;
                window.WordPageClosed -= BackToMyWords;
                window.DictionaryExportRequested -= ExportDictionary;
                window.DictionaryListRequested -= OpenDictionaryList;
                window.DictionaryReplaceRequested -= ReplaceDictionary;
                window.CloseSettings();
                // A profile name being typed: the keyboard is hidden (and closed again if it
                // was opened only for the name).
                Manager.Keyboard.EndInput();
            }
        }

        /// <summary>
        /// The screen changed: we stay in the settings. The window takes the screen
        /// size again and the page is redrawn (the "Display" tab shows the detected screen).
        /// The 1920 × 1080 unit page adapts by itself (Viewbox).
        /// </summary>
        public override bool AdaptToScreen()
        {
            if (_window != null)
            {
                _window.AdaptToScreen();
                // The keyboard has been redrawn at the new sizes (ModeManager): the name page
                // is placed again beside it.
                if (Manager.Keyboard.Visible)
                {
                    SendKeyboardZone();
                }
            }
            return true;
        }

        /// <summary>
        /// The caregiver's Escape key (called by App): if a value is being typed, the input is
        /// cancelled and we stay here. Returns true in that case.
        /// </summary>
        public bool CancelInput()
        {
            return _window != null && _window.CancelInput();
        }

        /// <summary>"Configure icons" button: opens the icon configuration screen.</summary>
        private void OpenIconConfig()
        {
            App.LogDetail("Settings: icon configuration");
            Manager.ChangeMode(new IconConfigMode());
        }

        /// <summary>
        /// "My words" button of the "Prediction" tab: the list of the words added to the
        /// keyboard, which comes back here, on this tab.
        /// </summary>
        private void OpenMyWords()
        {
            App.LogDetail("Settings: my words");
            Manager.ChangeMode(new KeyboardListMode(KeyboardListMode.ListKind.MyWords));
        }

        /// <summary>
        /// "Save" on the word page (issue #163): the word is added or fixed in the personal
        /// dictionary, then back to the "My words" list. If it cannot be (empty, a space, no
        /// letter, already known), the reason is shown under the box and we stay.
        /// </summary>
        private void SaveWord(string oldWord, string newWord)
        {
            string error = Manager.Keyboard.Predictor.SaveWord(oldWord, newWord);
            if (error != null)
            {
                if (_window != null)
                {
                    _window.ShowWordError(Texts.Get(error));
                }
                return;
            }
            Manager.ChangeMode(new KeyboardListMode(KeyboardListMode.ListKind.MyWords,
                Texts.Get(oldWord == null ? "list.words.added" : "list.words.fixed")));
        }

        /// <summary>"Export the dictionary" (issue #164): a dated copy, then where it went.</summary>
        private void ExportDictionary()
        {
            string message = DictionaryFiles.Export(Manager.Keyboard.Predictor);
            if (_window != null)
            {
                _window.ShowMessage(message);
            }
        }

        /// <summary>"Merge" or "Replace" (issue #164): the list of the exported dictionaries.</summary>
        private void OpenDictionaryList(bool replace)
        {
            App.LogDetail("Settings: dictionary list (" + (replace ? "replace" : "merge") + ")");
            Manager.ChangeMode(KeyboardListMode.ForDictionaries(replace));
        }

        /// <summary>"Yes" to "Replace My words with …?" (issue #164).</summary>
        private void ReplaceDictionary(FoundDictionary dictionary)
        {
            string message = DictionaryFiles.Replace(Manager.Keyboard.Predictor, dictionary);
            if (_window != null)
            {
                _window.ShowMessage(message);
            }
        }

        /// <summary>"Cancel" (or Escape) on the word page: back to the "My words" list.</summary>
        private void BackToMyWords()
        {
            Manager.ChangeMode(new KeyboardListMode(KeyboardListMode.ListKind.MyWords));
        }

        /// <summary>
        /// "Load a profile" button of the "Profiles" tab: the full-screen list of
        /// profiles, which comes back here (Profiles tab) with or without a choice.
        /// </summary>
        private void OpenProfileList()
        {
            App.LogDetail("Settings: profile list");
            Manager.ChangeMode(new KeyboardListMode(KeyboardListMode.ListKind.Profiles));
        }

        /// <summary>
        /// "Yes" to "Load profile ...?": the profile becomes the current settings
        /// (SettingsProfiles.Load). The keyboard, if open, reloads its layout, because the
        /// profile may have another language. We stay in the settings: the page is rebuilt
        /// with the new values and the message.
        /// </summary>
        private void LoadProfile(FoundProfile profile)
        {
            string message;
            if (SettingsProfiles.Load(profile.Path, out message))
            {
                Manager.Keyboard.SettingsReplaced();
            }
            if (_window != null)
            {
                _window.ShowMessage(message);
            }
        }

        /// <summary>
        /// The profile name page opens: the gaze keyboard is shown at its usual
        /// place (bottom or top, usual size), and the window places the page in the free part.
        /// If it cannot be shown, the page uses the whole height (real keyboard only).
        /// </summary>
        private void ShowKeyboard()
        {
            if (_window == null)
            {
                return;
            }
            if (Manager.Keyboard.ShowForInput())
            {
                SendKeyboardZone();
            }
            else
            {
                _window.SetKeyboardZone(0, 0);
            }
        }

        /// <summary>Tells the window where the keyboard is, in page units.</summary>
        private void SendKeyboardZone()
        {
            Rect bounds = Manager.Keyboard.ScreenBounds;
            if (bounds.IsEmpty)
            {
                _window.SetKeyboardZone(0, 0);
                return;
            }
            Point top = _window.ToPage(bounds.Left, bounds.Top);
            Point bottom = _window.ToPage(bounds.Left, bounds.Bottom);
            _window.SetKeyboardZone(top.Y, bottom.Y);
        }

        /// <summary>The profile name page closes: the keyboard is hidden again.</summary>
        private void HideKeyboard()
        {
            Manager.Keyboard.EndInput();
        }

        /// <summary>
        /// "Calibration" button of the "Tools" tab.
        ///
        /// Difficulty: the settings window is full screen and "always on top" (Topmost). If the
        /// eyetracker tool were started without doing anything, its window would be hidden
        /// behind. So we first HIDE the settings window (Hide: it still exists, it is simply
        /// no longer shown).
        ///
        /// Then we note all the windows shown BEFORE starting the tool: calibration mode
        /// will recognize the tool's window, a NEW window that becomes active (see
        /// CalibrationMode, issue #187). By hiding ours, Windows makes another window active
        /// (the previous application, a game...): it is in the list, so it is not taken for
        /// the tool.
        ///
        /// If starting fails, the window is shown again with the message.
        /// </summary>
        private void LaunchCalibration()
        {
            if (_window == null)
            {
                return;
            }
            App.LogDetail("Settings: calibration");
            _window.Hide();
            HashSet<IntPtr> shownBefore = CalibrationMode.WindowsShown();

            string message;
            if (Calibration.Launch(Manager.Gaze, out message))
            {
                // Quit() will close the settings window (already hidden).
                Manager.ChangeMode(new CalibrationMode(shownBefore));
            }
            else
            {
                _window.Show();
                _window.Activate();
                _window.ShowMessage(message);
            }
        }

        /// <summary>
        /// "Diagnostic" button of the "Tools" tab: back to movement mode (the settings window,
        /// always on top, would hide the Diagnostic window), then the Diagnostic window opens.
        /// </summary>
        private void OpenDiagnostic()
        {
            App.LogDetail("Settings: diagnostic");
            Manager.ChangeMode(new MovementMode());
            ((App)Application.Current).OpenDiagnostic();
        }

        /// <summary>
        /// "Website" or "User guide" button of the "About" tab: opens the address in the default
        /// browser, then goes back to movement mode (the settings window, always on top, would
        /// hide the browser). If the browser cannot be opened, we stay here with a message.
        /// </summary>
        private void OpenLink(string url)
        {
            if (_window == null)
            {
                return;
            }
            App.LogDetail("Settings: open " + url);
            try
            {
                // UseShellExecute: Windows opens the address with the default browser.
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                App.Log("Settings: cannot open " + url + ": " + ex.Message);
                _window.ShowMessage(Texts.Get("settings.about.linkFailed"));
                return;
            }
            Manager.ChangeMode(new MovementMode());
        }

        /// <summary>
        /// "Oui" to "Quitter Prunel ?" in the "Général" tab: closes Prunel, like the "Quit"
        /// button of the menu (App.OnExit releases the mouse buttons and keys).
        /// </summary>
        private void QuitPrunel()
        {
            App.Log("Settings: Prunel exit requested");
            Application.Current.Shutdown();
        }

        /// <summary>"Back" button: back to movement mode.</summary>
        private void Back()
        {
            App.LogDetail("Settings: back to movement mode");
            Manager.ChangeMode(new MovementMode());
        }
    }
}
