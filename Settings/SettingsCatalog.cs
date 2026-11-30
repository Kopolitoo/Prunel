using System;
using System.Collections.Generic;
using System.Globalization;

namespace Prunel
{
    /// <summary>
    /// A setting as it is SHOWN in settings mode: its displayed name, an explanation
    /// sentence, its unit, the step of the "−" and "+" buttons, and the way to read and write
    /// it in AppSettings.
    ///
    /// Two kinds of settings:
    ///   - a NUMBER (Smoothing, FixationDelay...): "−" button, value, "+" button;
    ///   - a YES / NO (DirectClick, MouseTracking...): a rounded SWITCH, like Bootstrap's
    ///     (replaces the two "No" and "Yes" buttons).
    ///     Variant: a choice between two words, for example "direct" or "relative"
    ///     for GameMouse. There, a switch would not say what each side means: the two
    ///     buttons are kept, one per word (see TwoChoices).
    ///   - a CHOICE among a few words (CircleColor...): "−" button, word, "+" button. It is
    ///     stored as a number (the word's place in the list) and "−" / "+" go round the list
    ///     (see Choice).
    ///
    /// Read and Write are "functions stored in a variable" (delegates). For example
    ///     p => p.Smoothing                 reads the smoothing of an AppSettings object p;
    ///     (p, v) => p.Smoothing = v        writes the value v into the smoothing of p.
    /// This way, a single class can show and change any setting.
    ///
    /// The limits (minimum, maximum) are NOT repeated here: after each change,
    /// AppSettings.Fix() brings the value back within its limits. They stay written in a
    /// single place.
    /// </summary>
    internal sealed class Setting
    {
        /// <summary>
        /// Numbers are shown with a POINT (0.16), as in settings.json.
        /// CultureInfo.InvariantCulture is the "neutral" .NET formatting, which
        /// uses the point.
        /// </summary>
        private static readonly CultureInfo Format = CultureInfo.InvariantCulture;

        private Setting()
        {
        }

        /// <summary>
        /// The key of the setting's texts in the language files (for example
        /// "setting.fixationDelay"): "&lt;key&gt;.name" is the displayed name, "&lt;key&gt;.help" the
        /// explanation (see Texts.cs). Also used in the log.
        /// </summary>
        public string Key { get; private set; }

        /// <summary>The symbol shown in front of the row (issue #165), see SettingsCatalog.SymbolOf.</summary>
        public string Symbol
        {
            get { return SettingsCatalog.SymbolOf(Key); }
        }

        /// <summary>The displayed name, in the current language (for example "Délai de fixation").</summary>
        public string Name
        {
            get { return Texts.Get(Key + ".name"); }
        }

        /// <summary>A short sentence, shown under the name, in the current language.</summary>
        public string Explanation
        {
            get { return Texts.Get(Key + ".help"); }
        }

        private string _unit;

        /// <summary>
        /// The unit, with its leading space (for example " s", " %") or "" for none. A unit
        /// with words ("unit.…" key, for example " crans/s") is read from the language file.
        /// </summary>
        public string Unit
        {
            get { return _unit.StartsWith("unit.", StringComparison.Ordinal) ? Texts.Get(_unit) : _unit; }
        }

        /// <summary>By how much "−" and "+" change the value.</summary>
        public double Step { get; private set; }

        /// <summary>Number of digits after the point, deduced from the step (0.05 → 2 digits).</summary>
        public int Decimals { get; private set; }

        /// <summary>
        /// The language keys of the words of a choice (see Choice), in order; null for the
        /// other settings.
        /// </summary>
        private string[] _choiceKeys;

        /// <summary>True for a choice among a few words (created by Choice).</summary>
        public bool IsChoice
        {
            get { return _choiceKeys != null; }
        }

        /// <summary>True for a yes / no setting (or a choice between two words).</summary>
        public bool YesNo { get; private set; }

        /// <summary>
        /// True for a real yes / no (created by YesOrNo): it is shown as a switch.
        /// False for a choice between two other words (TwoChoices): two buttons.
        /// </summary>
        public bool Switch { get; private set; }

        private string _wrongKey;
        private string _rightKey;

        /// <summary>The word of the left button ("false" value): usually "Non".</summary>
        public string WrongWord
        {
            get { return Texts.Get(_wrongKey); }
        }

        /// <summary>The word of the right button ("true" value): usually "Oui".</summary>
        public string RightWord
        {
            get { return Texts.Get(_rightKey); }
        }

        private Func<AppSettings, double> _readNumber;
        private Action<AppSettings, double> _writeNumber;
        private Func<AppSettings, bool> _readYesNo;
        private Action<AppSettings, bool> _writeYesNo;

        /// <summary>Called after each change (null = nothing special to do).</summary>
        public Action<AppSettings> AfterChange { get; private set; }

        /// <summary>Creates a numeric setting.</summary>
        public static Setting Number(string key, string unit, double step,
                                     Func<AppSettings, double> read, Action<AppSettings, double> write)
        {
            Setting r = new Setting();
            r.Key = key;
            r._unit = unit;
            r.Step = step;
            r.Decimals = CountDecimals(step);
            r._readNumber = read;
            r._writeNumber = write;
            return r;
        }

        /// <summary>
        /// Creates a choice among a few words. The value is the place of the word in
        /// choiceKeys (0 = the first); the words are keys of the language files. "−" and "+"
        /// go round the list: after the last word comes the first again.
        /// </summary>
        public static Setting Choice(string key, string[] choiceKeys,
                                     Func<AppSettings, int> read, Action<AppSettings, int> write)
        {
            Setting r = Number(key, "", 1, p => read(p), (p, v) => write(p, (int)v));
            r._choiceKeys = choiceKeys;
            return r;
        }

        /// <summary>Creates a yes / no setting. after: optional, called after each change.</summary>
        public static Setting YesOrNo(string key,
                                       Func<AppSettings, bool> read, Action<AppSettings, bool> write,
                                       Action<AppSettings> after = null)
        {
            Setting r = TwoChoices(key, "common.no", "common.yes", read, write, after);
            r.Switch = true;   // shown as a switch
            return r;
        }

        /// <summary>
        /// Creates a choice between two words. The setting is stored like a yes / no:
        /// "false" = wrongKey (left button), "true" = rightKey (right button). The words are
        /// keys of the language files.
        /// Example: TwoChoices("setting.relativeMouse", "setting.relativeMouse.left",
        /// "setting.relativeMouse.right", p => p.RelativeMouse, ...).
        /// </summary>
        public static Setting TwoChoices(string key, string wrongKey, string rightKey,
                                        Func<AppSettings, bool> read, Action<AppSettings, bool> write,
                                        Action<AppSettings> after = null)
        {
            Setting r = new Setting();
            r.Key = key;
            r._unit = "";
            r.YesNo = true;
            r._wrongKey = wrongKey;
            r._rightKey = rightKey;
            r._readYesNo = read;
            r._writeYesNo = write;
            r.AfterChange = after;
            return r;
        }

        public double ReadNumber(AppSettings p)
        {
            return _readNumber(p);
        }

        public bool ReadYesNo(AppSettings p)
        {
            return _readYesNo(p);
        }

        /// <summary>
        /// Writes a new value, brings it back within its limits (Fix) and rounds it to the
        /// number of decimals shown (to avoid 0.30000000000000004 after several "+").
        /// </summary>
        public void WriteNumber(AppSettings p, double val)
        {
            _writeNumber(p, Math.Round(val, Decimals));
            p.Fix();
        }

        public void WriteYesNo(AppSettings p, bool val)
        {
            _writeYesNo(p, val);
        }

        /// <summary>"−" (direction = -1) or "+" (direction = +1): one step more or less.</summary>
        public void Change(AppSettings p, int direction)
        {
            if (IsChoice)
            {
                // Round the list: (last + 1) → first, (first − 1) → last.
                int count = _choiceKeys.Length;
                int index = (ChoiceIndex(p) + direction + count) % count;
                WriteNumber(p, index);
                return;
            }
            WriteNumber(p, ReadNumber(p) + direction * Step);
        }

        /// <summary>Copies the value of "source" into "target" (for the "Default" button of a tab).</summary>
        public void Copy(AppSettings source, AppSettings target)
        {
            if (YesNo)
            {
                WriteYesNo(target, ReadYesNo(source));
            }
            else
            {
                WriteNumber(target, ReadNumber(source));
            }
        }

        /// <summary>The value ready to show, with its unit: "0.16", "0.8 s", "oui", "directe".</summary>
        public string Text(AppSettings p)
        {
            if (YesNo)
            {
                return (ReadYesNo(p) ? RightWord : WrongWord).ToLowerInvariant();
            }
            if (IsChoice)
            {
                return Texts.Get(_choiceKeys[ChoiceIndex(p)]);
            }
            return NumberText(ReadNumber(p)) + Unit;
        }

        /// <summary>The place of the current word of a choice, always within the list.</summary>
        private int ChoiceIndex(AppSettings p)
        {
            int index = (int)Math.Round(ReadNumber(p));
            return Math.Max(0, Math.Min(_choiceKeys.Length - 1, index));
        }

        /// <summary>The number alone, with a point and the right number of decimals (for input).</summary>
        public string NumberText(double val)
        {
            return val.ToString("F" + Decimals, Format);
        }

        /// <summary>
        /// Reads a number typed by the caregiver. Accepts the point AND the comma (0.16 or 0,16),
        /// and ignores the unit if it was typed ("0.8 s"). Returns false if it is not a number.
        /// </summary>
        public static bool ReadInput(string text, out double val)
        {
            string own = (text ?? "").Trim().Replace(',', '.');
            // Keep only the beginning: digits, minus sign and point.
            int end = 0;
            while (end < own.Length && ("0123456789.-".IndexOf(own[end]) >= 0))
            {
                end++;
            }
            return double.TryParse(own.Substring(0, end), NumberStyles.Float, Format, out val);
        }

        private static int CountDecimals(double step)
        {
            string text = step.ToString("0.########", Format);
            int point = text.IndexOf('.');
            return point < 0 ? 0 : text.Length - point - 1;
        }
    }

    /// <summary>A tab of settings mode: its name, its symbol and its settings (five at most).</summary>
    internal sealed class SettingsTab
    {
        public SettingsTab(string name, string symbol, params Setting[] settingsList)
        {
            Name = name;
            Symbol = symbol;
            Settings = new List<Setting>(settingsList);
        }

        /// <summary>The key of the tab ("tab.general"…): its identity, and its text key in the language files.</summary>
        public string Name { get; private set; }

        /// <summary>The displayed name, in the current language.</summary>
        public string Label
        {
            get { return Texts.Get(Name); }
        }

        /// <summary>Symbol of the Windows icon font (Segoe Fluent Icons / Segoe MDL2 Assets).</summary>
        public string Symbol { get; private set; }

        public List<Setting> Settings { get; private set; }
    }

    /// <summary>
    /// A CATEGORY of the left column of the settings (user request: "fewer
    /// buttons on the left"). A category groups a few tabs; only the open category shows its
    /// tabs, below it and indented ("collapsible categories", user's choice).
    /// </summary>
    internal sealed class SettingsCategory
    {
        public SettingsCategory(string name, string symbol, params string[] tabNames)
        {
            Name = name;
            Symbol = symbol;
            TabNames = new List<string>(tabNames);
        }

        /// <summary>The key of the category ("category.gaze"…), also its text key in the language files.</summary>
        public string Name { get; private set; }

        /// <summary>The displayed name, in the current language.</summary>
        public string Label
        {
            get { return Texts.Get(Name); }
        }

        /// <summary>Symbol of the Windows icon font (Segoe Fluent Icons / Segoe MDL2 Assets).</summary>
        public string Symbol { get; private set; }

        /// <summary>The keys of the tabs of the category, in display order.</summary>
        public List<string> TabNames { get; private set; }
    }

    /// <summary>
    /// THE LIST OF TABS AND SETTINGS of settings mode.
    ///
    /// The display order on the left is the one of the CATEGORIES (see
    /// "Categories" below): the "Tabs" list is only used to find a tab by its index. The first
    /// tab of the list ("Regard") is the one that opens by default.
    ///
    /// The sizes (anti-jitter, fixation radius, max speed, circle radius, icon size)
    /// are in % OF THE SCREEN HEIGHT (see ScreenMetrics.cs), and the "Display" tab gets
    /// "Interface size".
    ///
    /// Grouping validated by the user.
    ///
    /// To add a setting later: add it to AppSettings.cs (with its default value and its limits
    /// in Fix), then here, in the wanted tab (five at most per tab, so that nothing scrolls).
    /// The "Action choice" tab (formerly "Icons", name kept: tab.icons) is special: at the top,
    /// a big button that opens the icon configuration screen of the action choice
    /// (IconConfigMode); below it, two settings at most (from SettingsWindow.IconsRowsTop).
    /// Its "Default" button restores the original icon layout and its settings.
    ///
    /// The "Tools" tab (before "About") has no setting either: two big buttons, "Calibration" and
    /// "Diagnostic". It has no "Default" button (there is
    /// nothing to restore).
    ///
    /// The "Profiles" tab (before "Tools") has no setting nor "Default": two big
    /// buttons to save the current settings and load a profile.
    ///
    /// The "About" tab (after "Tools", last) has no setting nor "Default": the version
    /// number and two buttons that open the website and the user guide in the browser.
    /// </summary>
    internal static class SettingsCatalog
    {
        /// <summary>
        /// The symbol shown in front of each setting row (issue #165), in the icon font of the
        /// tabs (Segoe Fluent Icons / Segoe MDL2 Assets). A setting missing from this list gets
        /// the gear (E713). The same symbol may serve several settings (stopwatch = a delay).
        /// </summary>
        private static readonly Dictionary<string, string> SettingSymbols = new Dictionary<string, string>
        {
            { "setting.smoothing", "\uE9E9" },   // equalizer
            { "setting.cursorDeadZone", "\uE8B3" },   // dotted square
            { "setting.maxMeasureAge", "\uE823" },   // clock
            { "setting.mouseTracking", "\uE890" },   // eye
            { "setting.fixationRadius", "\uE707" },   // pin
            { "setting.fixationDelay", "\uE916" },   // stopwatch
            { "setting.maxFixationSpeed", "\uE945" },   // lightning
            { "setting.directClick", "\uE7C9" },   // hand
            { "setting.directClickDelay", "\uE916" },   // stopwatch
            { "setting.activationDelay", "\uE916" },   // stopwatch
            { "setting.optionsIconDelay", "\uE712" },   // "…"
            { "setting.menuDelay", "\uE700" },   // menu
            { "setting.menuCloseDelay", "\uE711" },   // cross
            { "setting.doubleClickGap", "\uE769" },   // pause
            { "setting.autoPause", "\uE769" },   // pause
            { "setting.autoPauseDelay", "\uE916" },   // stopwatch
            { "setting.holdReleaseDelay", "\uE7C9" },   // hand
            { "setting.circleRadius", "\uE7C8" },   // circle
            { "setting.captureRadius", "\uE722" },   // camera
            { "setting.iconSize", "\uE71D" },   // grid
            { "setting.interfaceSize", "\uE740" },   // full screen
            { "setting.showLabels", "\uE8EC" },   // tag
            { "setting.circleColor", "\uE790" },   // palette
            { "setting.circleThickness", "\uE771" },   // brush
            { "setting.highContrast", "\uE706" },   // sun
            { "setting.nightMode", "\uE708" },   // moon
            { "setting.magnifierBeforeAction", "\uE71E" },   // magnifier
            { "setting.magnifierZoom", "\uE8A3" },   // zoom in
            { "setting.magnifierDelay", "\uE916" },   // stopwatch
            { "setting.androidPauseDuration", "\uE769" },   // pause
            { "setting.dragDuration", "\uE7C9" },   // hand
            { "setting.maxScrollSpeed", "\uE945" },   // lightning
            { "setting.startScrollSpeed", "\uE768" },   // play
            { "setting.scrollInactiveWindows", "\uE8A7" },   // windows
            { "setting.relativeMouse", "\uE7FC" },   // gamepad
            { "setting.gamepadRelative", "\uE7FC" },   // gamepad
            { "setting.gameSmoothing", "\uE9E9" },   // equalizer
            { "setting.gameCursorDeadZone", "\uE8B3" },   // dotted square
            { "setting.gameSensitivity", "\uE945" },   // lightning
            { "setting.openingAnimation", "\uE768" },   // play
            { "setting.openingDuration", "\uE916" },   // stopwatch
            { "setting.choiceBackgroundTransparency", "\uE8B9" },   // picture
            { "setting.keyDelay", "\uE916" },   // stopwatch
            { "setting.keyRepeat", "\uE8EE" },   // repeat
            { "setting.autoCapitalize", "\uE8D2" },   // font
            { "setting.keyboardHeight", "\uE70E" },   // up arrow
            { "setting.keyboardSize", "\uE740" },   // full screen
            { "setting.lengthPenalty", "\uE8CB" },   // sort
            { "setting.keySound", "\uE765" },   // keyboard
            { "setting.buttonSound", "\uE767" },   // speaker
            { "setting.computerBell", "\uE770" },   // computer
            { "setting.bellDuration", "\uE916" },   // stopwatch
            { "setting.bellVolume", "\uE767" },   // speaker
            { "setting.bellWindowsVolume", "\uE767" },   // speaker
            { "setting.alexaBell", "\uE7F5" },   // speakers
            { "setting.startWithWindows", "\uE7E8" },   // power
            { "setting.detailedLog", "\uE8A5" },   // document
            { "setting.shortcut1", "\uE71D" },   // grid (the shortcuts button of the menu)
            { "setting.shortcut2", "\uE71D" },
            { "setting.shortcut3", "\uE71D" },
            { "setting.shortcut4", "\uE71D" },
        };

        /// <summary>The symbol of a setting (see SettingSymbols), the gear if it has none.</summary>
        public static string SymbolOf(string key)
        {
            string symbol;
            return SettingSymbols.TryGetValue(key, out symbol) ? symbol : "\uE713";
        }

        /// <summary>The name of the "Icons" tab, recognized by SettingsWindow.</summary>
        public const string IconsTabName = "tab.icons";

        /// <summary>The index of the "Icons" tab in the list (to come back to it after the configuration).</summary>
        public static int IconsTabIndex
        {
            get { return Math.Max(0, Tabs.FindIndex(o => o.Name == IconsTabName)); }
        }

        /// <summary>
        /// The name of the "General" tab, recognized by SettingsWindow (which adds the
        /// language and "Quit Prunel" buttons to it).
        /// </summary>
        public const string GeneralTabName = "tab.general";

        /// <summary>
        /// The name of the "Prediction" tab, recognized by SettingsWindow (which adds the "My
        /// words" button to it, issue #163).
        /// </summary>
        public const string PredictionTabName = "tab.prediction";

        /// <summary>The index of the "Prediction" tab (to come back to it after the "My words" list).</summary>
        public static int PredictionTabIndex
        {
            get { return Math.Max(0, Tabs.FindIndex(o => o.Name == PredictionTabName)); }
        }

        /// <summary>
        /// The name of the "Tools" tab (calibration and diagnostic), recognized by
        /// SettingsWindow.
        /// </summary>
        public const string ToolsTabName = "tab.tools";

        /// <summary>
        /// The name of the "About" tab (version, website, user guide), recognized by
        /// SettingsWindow (issue #92).
        /// </summary>
        public const string AboutTabName = "tab.about";

        /// <summary>Name of the "Couleurs" tab (step color-themes).</summary>
        public const string ColorsTabName = "tab.colors";

        /// <summary>
        /// The "Bell" tab (computer bell): four settings, then a "Test" button (issue #162).
        /// </summary>
        public const string BellTabName = "tab.bell";

        /// <summary>The name of the "Shortcuts" tab (step shortcuts-menu).</summary>
        public const string ShortcutsTabName = "tab.shortcuts";

        /// <summary>The "Alexa" tab (call bell on an Alexa speaker): one setting and three buttons.</summary>
        public const string AlexaTabName = "tab.alexa";

        /// <summary>
        /// The name of the "Profiles" tab, recognized by SettingsWindow, which puts two
        /// big buttons there: "Save the current settings" and "Load a profile".
        /// </summary>
        public const string ProfilesTabName = "tab.profiles";

        /// <summary>The index of the "Profiles" tab (to come back to it after the list of profiles).</summary>
        public static int ProfilesTabIndex
        {
            get { return Math.Max(0, Tabs.FindIndex(o => o.Name == ProfilesTabName)); }
        }

        /// <summary>
        /// THE CATEGORIES of the left column, in display order, with the names of
        /// their tabs. Each tab of "Tabs" must be in exactly one category (otherwise it could no
        /// longer be reached with the gaze).
        /// Symbols: E890 = open eye ("view"), E7C9 = touching hand ("actions"),
        /// E7F4 = screen, E770 = computer ("system").
        /// </summary>
        public static readonly List<SettingsCategory> Categories = new List<SettingsCategory>
        {
            new SettingsCategory("category.gaze", "\uE890", "tab.gaze", "tab.fixation", "tab.delays", "tab.pause"),
            new SettingsCategory("category.actions", "\uE7C9", "tab.magnifierDrag", "tab.scroll", IconsTabName, ShortcutsTabName, BellTabName, AlexaTabName),
            new SettingsCategory("category.display", "\uE7F4", "tab.display", ColorsTabName, "tab.keyboard", PredictionTabName, "tab.sound", "tab.game"),
            new SettingsCategory("category.system", "\uE770", GeneralTabName, ProfilesTabName, ToolsTabName, AboutTabName)
        };

        /// <summary>
        /// The index of the category containing tab number "tab" (0 if none, which should not
        /// happen).
        /// </summary>
        public static int CategoryOf(int tab)
        {
            if (tab < 0 || tab >= Tabs.Count)
            {
                return 0;
            }
            string name = Tabs[tab].Name;
            return Math.Max(0, Categories.FindIndex(c => c.TabNames.Contains(name)));
        }

        /// <summary>
        /// The indexes (in "Tabs") of the tabs of category "category", in display order. A name
        /// that cannot be found is ignored.
        /// </summary>
        public static List<int> TabsOf(int category)
        {
            List<int> numbers = new List<int>();
            foreach (string name in Categories[category].TabNames)
            {
                int num = Tabs.FindIndex(o => o.Name == name);
                if (num >= 0)
                {
                    numbers.Add(num);
                }
            }
            return numbers;
        }

        public static readonly List<SettingsTab> Tabs = new List<SettingsTab>
        {
            // E7B3 = eye ("Gaze")
            new SettingsTab("tab.gaze", "",
                Setting.Number("setting.smoothing", "", 0.01,
                               p => p.Smoothing, (p, v) => p.Smoothing = v),
                Setting.Number("setting.cursorDeadZone", " %", 0.1,
                               p => p.CursorDeadZone, (p, v) => p.CursorDeadZone = v),
                Setting.Number("setting.maxMeasureAge", " ms", 50,
                               p => p.MaxMeasureAge, (p, v) => p.MaxMeasureAge = v),
                Setting.YesOrNo("setting.mouseTracking",
                                 p => p.MouseTracking, (p, v) => p.MouseTracking = v)),

            // E707 = pin ("Fixation": a fixated point)
            new SettingsTab("tab.fixation", "",
                Setting.Number("setting.fixationRadius", " %", 0.1,
                               p => p.FixationRadius, (p, v) => p.FixationRadius = v),
                Setting.Number("setting.fixationDelay", " s", 0.1,
                               p => p.FixationDelay, (p, v) => p.FixationDelay = v),
                Setting.Number("setting.maxFixationSpeed", " %/s", 2,
                               p => p.MaxFixationSpeed, (p, v) => p.MaxFixationSpeed = v),
                Setting.YesOrNo("setting.directClick",
                                 p => p.DirectClick, (p, v) => p.DirectClick = v),
                Setting.Number("setting.directClickDelay", " s", 0.1,
                               p => p.DirectClickDelay, (p, v) => p.DirectClickDelay = v)),

            // E916 = stopwatch ("Delays")
            new SettingsTab("tab.delays", "",
                Setting.Number("setting.activationDelay", " s", 0.1,
                               p => p.ActivationDelay, (p, v) => p.ActivationDelay = v),
                Setting.Number("setting.optionsIconDelay", " s", 0.1,
                               p => p.OptionsIconDelay, (p, v) => p.OptionsIconDelay = v),
                Setting.Number("setting.menuDelay", " s", 0.1,
                               p => p.MenuDelay, (p, v) => p.MenuDelay = v),
                Setting.Number("setting.menuCloseDelay", " s", 0.1,
                               p => p.MenuCloseDelay, (p, v) => p.MenuCloseDelay = v),
                // Issue #59: pause between the two clicks of the action choice double click.
                Setting.Number("setting.doubleClickGap", " ms", 50,
                               p => p.DoubleClickGap, (p, v) => p.DoubleClickGap = v)),

            // E769 = pause ("Pause"): the automatic pause (see ModeManager.WatchAutoPause).
            // A tab of its own: a page holds at most 5 setting rows, and "Delays" has 5.
            new SettingsTab("tab.pause", "\uE769",
                Setting.YesOrNo("setting.autoPause",
                                 p => p.AutoPause, (p, v) => p.AutoPause = v),
                // By 1 s steps (issue #160): 5 s steps were too coarse.
                Setting.Number("setting.autoPauseDelay", " s", 1,
                               p => p.AutoPauseDelay, (p, v) => p.AutoPauseDelay = v),
                // Issue #158: the other "stop by itself", the held button released by a fixed
                // gaze (0 = off). Here because "Delays" is full.
                Setting.Number("setting.holdReleaseDelay", " s", 0.1,
                               p => p.HoldReleaseDelay, (p, v) => p.HoldReleaseDelay = v)),

            // E7F4 = screen ("Display")
            new SettingsTab("tab.display", "",
                Setting.Number("setting.circleRadius", " %", 0.2,
                               p => p.CircleRadius, (p, v) => p.CircleRadius = v),
                // Issue #123: size of the photo of the magnifier and of the action choice.
                Setting.Number("setting.captureRadius", " %", 0.2,
                               p => p.CaptureRadius, (p, v) => p.CaptureRadius = v),
                Setting.Number("setting.iconSize", " %", 0.2,
                               p => p.IconSize, (p, v) => p.IconSize = v),
                Setting.Number("setting.interfaceSize", " %", 25,
                               p => p.InterfaceSize, (p, v) => p.InterfaceSize = v),
                Setting.YesOrNo("setting.showLabels",
                                 p => p.ShowLabels, (p, v) => p.ShowLabels = v)),

            // E790 = colour palette ("Colours"): step color-themes, the look of the gaze circle.
            new SettingsTab(ColorsTabName, "\uE790",
                Setting.Choice("setting.circleColor", CircleColors.TextKeys,
                               p => p.CircleColorIndex, (p, v) => p.CircleColorIndex = v),
                Setting.Number("setting.circleThickness", " %", 25,
                               p => p.CircleThickness, (p, v) => p.CircleThickness = v),
                Setting.YesOrNo("setting.highContrast",
                                 p => p.HighContrast, (p, v) => p.HighContrast = v),
                // Softer colours on Prunel's screens (see Palette).
                Setting.YesOrNo("setting.nightMode",
                                 p => p.NightMode, (p, v) => p.NightMode = v)),

            // E71E = magnifier ("Magnifier, drag")
            new SettingsTab("tab.magnifierDrag", "",
                Setting.YesOrNo("setting.magnifierBeforeAction",
                                 p => p.MagnifierBeforeAction, (p, v) => p.MagnifierBeforeAction = v),
                Setting.Number("setting.magnifierZoom", " ×", 0.5,
                               p => p.MagnifierZoom, (p, v) => p.MagnifierZoom = v),
                Setting.Number("setting.magnifierDelay", " s", 0.1,
                               p => p.MagnifierDelay, (p, v) => p.MagnifierDelay = v),
                Setting.Number("setting.androidPauseDuration", " s", 0.1,
                               p => p.AndroidPauseDuration, (p, v) => p.AndroidPauseDuration = v),
                Setting.Number("setting.dragDuration", " s", 0.05,
                               p => p.DragDuration, (p, v) => p.DragDuration = v)),

            // EC8F = up and down arrows ("Scroll")
            new SettingsTab("tab.scroll", "\uEC8F",
                Setting.Number("setting.maxScrollSpeed", "unit.notchesPerSecond", 1,
                               p => p.MaxScrollSpeed, (p, v) => p.MaxScrollSpeed = v),
                // Speed as soon as the gaze leaves the circle (issue #183).
                Setting.Number("setting.startScrollSpeed", "unit.notchesPerSecond", 0.1,
                               p => p.StartScrollSpeed, (p, v) => p.StartScrollSpeed = v),
                // Windows setting, applied by WheelScroller.
                Setting.YesOrNo("setting.scrollInactiveWindows",
                                 p => p.ScrollInactiveWindows, (p, v) => p.ScrollInactiveWindows = v,
                                 p => WheelScroller.Apply(p.ScrollInactiveWindows))),

            // E7FC = gamepad ("Game")
            new SettingsTab("tab.game", "\uE7FC",
                Setting.TwoChoices("setting.relativeMouse",
                                  "setting.relativeMouse.left", "setting.relativeMouse.right",
                                  p => p.RelativeMouse, (p, v) => p.RelativeMouse = v),
                Setting.TwoChoices("setting.gamepadRelative",
                                  "setting.gamepadRelative.left", "setting.gamepadRelative.right",
                                  p => p.GamepadRelative, (p, v) => p.GamepadRelative = v),
                Setting.Number("setting.gameSmoothing", "", 0.01,
                               p => p.GameSmoothing, (p, v) => p.GameSmoothing = v),
                // Own anti-jitter of game mode (issue #124), by 0.05 % steps to aim finely.
                Setting.Number("setting.gameCursorDeadZone", " %", 0.05,
                               p => p.GameCursorDeadZone, (p, v) => p.GameCursorDeadZone = v),
                Setting.Number("setting.gameSensitivity", " ×", 0.1,
                               p => p.GameSensitivity, (p, v) => p.GameSensitivity = v)),

            // E71D = grid of squares ("Action choice", formerly "Icons"): a "Configure icons"
            // button (see SettingsWindow.BuildIconsTab), then the settings of the black screen
            // of the action choice and of the magnifier (issue #154), below the button.
            new SettingsTab(IconsTabName, "\uE71D",
                Setting.YesOrNo("setting.openingAnimation",
                                 p => p.OpeningAnimation, (p, v) => p.OpeningAnimation = v),
                // Issue #161: how long the opening animation lasts.
                Setting.Number("setting.openingDuration", " s", 0.1,
                               p => p.OpeningDuration, (p, v) => p.OpeningDuration = v),
                // Issue #155: see the real screen around the photo, up to no background at all.
                Setting.Number("setting.choiceBackgroundTransparency", " %", 10,
                               p => p.ChoiceBackgroundTransparency, (p, v) => p.ChoiceBackgroundTransparency = v)),

            // E765 = keyboard ("Keyboard")
            new SettingsTab("tab.keyboard", "\uE765",
                Setting.Number("setting.keyDelay", " s", 0.1,
                               p => p.KeyDelay, (p, v) => p.KeyDelay = v),
                Setting.YesOrNo("setting.keyRepeat",
                                 p => p.KeyRepeat, (p, v) => p.KeyRepeat = v),
                Setting.YesOrNo("setting.autoCapitalize",
                                 p => p.AutoCapitalize, (p, v) => p.AutoCapitalize = v),
                Setting.Number("setting.keyboardHeight", " %", 5,
                               p => p.KeyboardHeight, (p, v) => p.KeyboardHeight = v),
                // Custom size, 30 to 100 % by 5 % steps (issue #107). Changing it brings the
                // "Taille" button of the keyboard bar back to "custom", so it is seen at once.
                Setting.Number("setting.keyboardSize", " %", 5,
                               p => p.KeyboardSize, (p, v) =>
                               {
                                   p.KeyboardSize = v;
                                   p.KeyboardSizeChoice = AppSettings.CustomSizeText;
                               })),

            // E82F = light bulb ("Prediction"): the word prediction of the gaze keyboard
            // (see WordPredictor). A tab of its own: "Keyboard" already has 5 rows, the maximum.
            // Below the row: the "My words" button (see SettingsWindow.BuildMyWordsButton).
            new SettingsTab(PredictionTabName, "\uE82F",
                // Issue #122: short words first, 1.0 (no preference) to 2.0.
                Setting.Number("setting.lengthPenalty", "", 0.1,
                               p => p.LengthPenalty, (p, v) => p.LengthPenalty = v)),

            // E767 = speaker ("Sound"): the optional sound feedback (see SoundFeedback).
            new SettingsTab("tab.sound", "\uE767",
                Setting.YesOrNo("setting.keySound",
                                 p => p.KeySound, (p, v) => p.KeySound = v),
                Setting.YesOrNo("setting.buttonSound",
                                 p => p.ButtonSound, (p, v) => p.ButtonSound = v)),

            // E71D = grid of squares, like the shortcuts button of the menu ("Shortcuts"): the
            // four places of the shortcuts column, from bottom to top (issue #147). Each one is
            // a choice among MenuShortcuts (or no button).
            new SettingsTab(ShortcutsTabName, "\uE71D",
                Setting.Choice("setting.shortcut1", MenuShortcuts.TextKeys,
                               p => p.Shortcut1Index, (p, v) => p.Shortcut1Index = v),
                Setting.Choice("setting.shortcut2", MenuShortcuts.TextKeys,
                               p => p.Shortcut2Index, (p, v) => p.Shortcut2Index = v),
                Setting.Choice("setting.shortcut3", MenuShortcuts.TextKeys,
                               p => p.Shortcut3Index, (p, v) => p.Shortcut3Index = v),
                Setting.Choice("setting.shortcut4", MenuShortcuts.TextKeys,
                               p => p.Shortcut4Index, (p, v) => p.Shortcut4Index = v)),

            // E7ED = ringer ("Bell"): the call bell of the menu (see BellRinger, ComputerBell).
            // Below the rows: a "Test" button (see SettingsWindow.BuildBellTab, issue #162).
            new SettingsTab(BellTabName, "\uE7ED",
                Setting.YesOrNo("setting.computerBell",
                                 p => p.ComputerBell, (p, v) => p.ComputerBell = v),
                Setting.Number("setting.bellDuration", " s", 1,
                               p => p.BellDuration, (p, v) => p.BellDuration = v),
                Setting.Number("setting.bellVolume", " %", 10,
                               p => p.BellVolume, (p, v) => p.BellVolume = v),
                // Windows volume during the ringing, 0 = not touched (user request).
                Setting.Number("setting.bellWindowsVolume", " %", 10,
                               p => p.BellWindowsVolume, (p, v) => p.BellWindowsVolume = v)),

            // E7F5 = speakers ("Alexa"): the Alexa bell (see VoiceMonkeyBell). One yes / no,
            // then the buttons to paste the token and the device, and "Test" (see
            // SettingsWindow.BuildAlexaTab).
            new SettingsTab(AlexaTabName, "\uE7F5",
                Setting.YesOrNo("setting.alexaBell",
                                 p => p.AlexaBell, (p, v) => p.AlexaBell = v)),

            // E713 = gear ("General")
            new SettingsTab(GeneralTabName, "",
                Setting.YesOrNo("setting.startWithWindows",
                                 p => p.StartWithWindows, (p, v) => p.StartWithWindows = v,
                                 p => WindowsStartup.Apply(p.StartWithWindows)),
                // Short log (no) or detailed log (yes), see App.LogDetail.
                Setting.YesOrNo("setting.detailedLog",
                                 p => p.DetailedLog, (p, v) => p.DetailedLog = v)),

            // E77B = person ("Profiles"): no setting, two big buttons "Save the current
            // settings" and "Load a profile" (see SettingsWindow.BuildProfilesTab).
            new SettingsTab(ProfilesTabName, "\uE77B"),

            // E90F = wrench ("Tools"): no setting, two big buttons "Calibration" and
            // "Diagnostic" (see SettingsWindow.BuildToolsTab).
            new SettingsTab(ToolsTabName, "\uE90F"),

            // E946 = "i" in a circle ("About"): no setting, the version and two medium
            // buttons "Website" and "User guide" (see SettingsWindow.BuildAboutTab).
            new SettingsTab(AboutTabName, "\uE946")
        };
    }
}
