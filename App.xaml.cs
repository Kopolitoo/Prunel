using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows;

namespace Prunel
{
    /// <summary>
    /// The application class: entry point of the program.
    ///
    /// Only one instance of Prunel at a time, and the [StartWithWindows] option.
    ///
    /// It reads the settings, creates the shared "model" objects (cursor, gaze), opens the
    /// full-screen overlay and the mode manager, and watches the Escape key.
    /// There is no toolbar: everything goes through the gaze, and the
    /// menu bar opens by looking down, below the screen.
    /// It also makes sure, in all circumstances, that the mouse buttons are released when
    /// closing.
    ///
    /// Reminder: "partial" means the class is written in two pieces, this one and another
    /// one generated automatically from App.xaml.
    /// </summary>
    public partial class App : Application
    {
        private IGazeSource _gaze;
        private OverlayWindow _layer;
        private ModeManager _modes;
        private KeyboardHook _keyboard;
        private DiagnosticWindow _diagnostic;

        /// <summary>
        /// The single-instance "lock". A Mutex is a named Windows object; only one
        /// program at a time can own it. The first Prunel takes it; a second Prunel sees it
        /// is already taken, and closes at once.
        /// "Local\": the name applies to the user's Windows session.
        /// </summary>
        private const string LockName = "Local\\Prunel-InstanceUnique";
        private Mutex _singleInstanceMutex;

        // True for a second Prunel, which closes without doing anything (see OnStartup / OnExit).
        private bool _extraInstance;

        /// <summary>
        /// The "repair" signal (issue #187). An EventWaitHandle is a named Windows object that
        /// one program can "set" and another one can wait for. A second Prunel sets it before
        /// closing; the running Prunel, which waits for it, then repairs itself (see
        /// RepairFromSecondLaunch). So launching Prunel again (by voice, with a shortcut...) is
        /// a way out when the gaze no longer works.
        /// </summary>
        private const string RepairSignalName = "Local\\Prunel-Repair";
        private EventWaitHandle _repairSignal;

        /// <summary>
        /// Called by WPF when the program starts.
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // A single instance (specification, "General operation"): two Prunels at the same
            // time would draw two circles and send double clicks.
            // If Prunel is already running, this one closes at once, without showing anything.
            bool isFirst;
            _singleInstanceMutex = new Mutex(true, LockName, out isFirst);
            if (!isFirst)
            {
                _extraInstance = true;
                Log("Second launch of Prunel: an instance is already running, asking it to repair itself, closing");
                AskRunningPrunelToRepair();
                Shutdown();
                return;
            }

            // Prunel was called GazeBar before: its old folders become the Prunel folders,
            // before anything is read or written (see FormerName).
            FormerName.Migrate();

            Log("Prunel " + Version + " starting");
            FormerName.WriteLog();

            // "UI access" (see Platform/UiAccess.cs): only the "full installation" has it.
            Log("UI access: " + (UiAccess.IsActive() ? "yes" : "no"));

            // Safety nets: whatever the error, release the mouse buttons and the Ctrl, Shift,
            // Alt keys (a button or key left pressed would disturb the whole computer),
            // and write the error to the log.
            DispatcherUnhandledException += (sender, args) =>
            {
                MouseInjector.ReleaseAll();
                KeyboardInjector.ReleaseAll();
                Log("UNHANDLED ERROR (UI): " + args.Exception);
                args.Handled = true;   // prevents the program from closing abruptly
            };
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
            {
                MouseInjector.ReleaseAll();
                KeyboardInjector.ReleaseAll();
                Log("UNHANDLED ERROR (.NET): " + args.ExceptionObject);
            };

            // The settings first: everything else uses them.
            AppSettings.Initialize();

            // The interface texts, in the chosen language.
            Texts.Load(AppSettings.Current.Language);

            // Start with Windows: the registry is made to match the settings file
            // (and the program path is updated if it was moved).
            WindowsStartup.Apply(AppSettings.Current.StartWithWindows);

            // Scrolling inactive windows: the Windows setting is made to match the
            // settings file (see WheelScroller).
            WheelScroller.Apply(AppSettings.Current.ScrollInactiveWindows);

            // The real gaze, provided by the eyetracker engine. If it is unavailable, the
            // program still starts (see IGazeSource.ErrorMessage).
            // The eyetracker DLLs are not shipped with Prunel: they are
            // first searched for on the PC (see EyetrackerLoader.cs), before any use of the gaze.
            EyetrackerLoader.Install();
            _gaze = new EyetrackerGazeSource();
            _gaze.Start();

            // The program only stops on request ("Quit Prunel" button of the menu): closing
            // the Diagnostic window must not close everything.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // The full-screen overlay, transparent to clicks, and the mode manager.
            // We start in movement mode (the default mode of the specification).
            _layer = new OverlayWindow();
            _modes = new ModeManager(_gaze, _layer);
            _layer.Show();
            _layer.BringToFront();
            _modes.Start(new MovementMode());

            // If Windows hid the cursor (Prunel started alone at startup,
            // without a physical mouse), make it reappear (see CursorWaker).
            CursorWaker.Check();

            // The caregiver's Escape key: back to movement mode, from any mode.
            _keyboard = new KeyboardHook();
            _keyboard.EscapePressed += OnEscape;
            _keyboard.KeepEscape = EscapeKeptByPrunel;
            // A key from a real keyboard or from Dragon: the gaze keyboard's current word may
            // no longer match the text (issue #96).
            _keyboard.OtherKeyPressed += () => _modes.Keyboard.ForgetAfterOutsideInput();
            _keyboard.Install();

            // A second launch of Prunel repairs this one (issue #187).
            WaitForRepairSignal();
        }

        /// <summary>
        /// Second Prunel: sets the "repair" signal of the running Prunel (see
        /// RepairSignalName). If it does not exist (older version running), nothing happens.
        /// </summary>
        private static void AskRunningPrunelToRepair()
        {
            try
            {
                using (EventWaitHandle signal = EventWaitHandle.OpenExisting(RepairSignalName))
                {
                    signal.Set();
                }
            }
            catch (Exception ex)
            {
                Log("Second launch of Prunel: repair signal not sent: " + ex.Message);
            }
        }

        /// <summary>
        /// Creates the "repair" signal and waits for it on a separate thread (waiting on the
        /// interface thread would freeze Prunel). "IsBackground": this thread does not keep
        /// the program alive when it closes. When the signal comes, the repair is done on the
        /// interface thread (Dispatcher.BeginInvoke), like everything that touches the modes.
        /// </summary>
        private void WaitForRepairSignal()
        {
            try
            {
                _repairSignal = new EventWaitHandle(false, EventResetMode.AutoReset, RepairSignalName);
            }
            catch (Exception ex)
            {
                Log("Repair signal unavailable: " + ex.Message);
                return;
            }

            Thread watcher = new Thread(() =>
            {
                try
                {
                    while (_repairSignal.WaitOne())
                    {
                        Dispatcher.BeginInvoke(new Action(RepairFromSecondLaunch));
                    }
                }
                catch (Exception)
                {
                    // The signal was closed (Prunel is stopping): the thread ends.
                }
            });
            watcher.IsBackground = true;
            watcher.Name = "Prunel repair signal";
            watcher.Start();
        }

        /// <summary>
        /// Prunel was launched a second time (issue #187): the user may be stuck without gaze
        /// (for example after the calibration). As with the Escape key, the mouse buttons and
        /// the Ctrl, Shift, Alt keys are released and Prunel returns to movement mode; in
        /// addition, it reconnects to the eyetracker and brings its overlay back to the front.
        /// </summary>
        private void RepairFromSecondLaunch()
        {
            if (_modes == null)
            {
                return;
            }
            Log("Second launch of Prunel: repairing (gaze reconnected, movement mode)");
            MouseInjector.ReleaseAll();
            KeyboardInjector.ReleaseAll();
            _modes.ReconnectGaze("Prunel launched again");
            if (!(_modes.CurrentMode is MovementMode))
            {
                _modes.ChangeMode(new MovementMode());
            }
            _layer.BringToFront();
        }

        /// <summary>
        /// True if Prunel uses Escape for itself and the other programs must not receive it
        /// (user request): in scroll mode (Escape leaves it) and when the gaze keyboard is open
        /// in movement mode (Escape closes it). Elsewhere, Escape is also passed on to the active
        /// program. Called inside the keyboard hook: it must answer very quickly.
        /// </summary>
        private bool EscapeKeptByPrunel()
        {
            if (_modes == null)
            {
                return false;
            }
            Mode mode = _modes.CurrentMode;
            return mode is ScrollMode || (mode is MovementMode && _modes.Keyboard.IsOpen);
        }

        /// <summary>
        /// Escape key (for the caregiver): the mouse buttons and modifier keys are released for
        /// safety (a drag and drop in progress is interrupted) and we return to movement mode,
        /// unless we are already there. In movement mode, it closes the gaze keyboard.
        /// The key also reaches the active program, except in scroll mode and when the gaze
        /// keyboard is open (see EscapeKeptByPrunel).
        ///
        /// fromOtherSoftware: the key was simulated by other software, such as Dragon when the
        /// user says "Escape" (issue #51). It acts exactly like the real key; only the log
        /// tells them apart.
        /// </summary>
        private void OnEscape(bool fromOtherSoftware)
        {
            if (_modes == null)
            {
                return;
            }

            // In movement mode, Escape closes the gaze keyboard if it is open.
            // (The Escape key of the gaze keyboard is simulated: it does not arrive here, see
            // KeyboardHook.)
            if (_modes.CurrentMode is MovementMode)
            {
                if (_modes.Keyboard.IsOpen)
                {
                    App.LogDetail("Escape key: closing the gaze keyboard");
                    _modes.Keyboard.Close();
                }
                return;
            }

            // Settings mode: during keyboard input, Escape only cancels the input.
            SettingsMode settings = _modes.CurrentMode as SettingsMode;
            if (settings != null && settings.CancelInput())
            {
                return;
            }

            // Icon configuration screen: Escape returns to the settings.
            IconConfigMode configuration = _modes.CurrentMode as IconConfigMode;
            if (configuration != null)
            {
                configuration.BackToSettings();
                return;
            }
            // Keyboard lists: Escape acts like "Back" (My words → settings).
            KeyboardListMode list = _modes.CurrentMode as KeyboardListMode;
            if (list != null)
            {
                list.Back();
                return;
            }
            // Home page: Escape acts like "Back" (bulb → devices, question → "No").
            HomeMode home = _modes.CurrentMode as HomeMode;
            if (home != null)
            {
                home.Back();
                return;
            }
            App.LogDetail("Escape key" + (fromOtherSoftware ? " (simulated by other software)" : "") + ": back to movement mode");
            MouseInjector.ReleaseAll();
            KeyboardInjector.ReleaseAll();
            _modes.ChangeMode(new MovementMode());
        }

        /// <summary>
        /// Opens the Diagnostic window (menu button). Only one at a time: if it is already open,
        /// it is simply brought to the front.
        /// </summary>
        internal void OpenDiagnostic()
        {
            if (_diagnostic == null)
            {
                _diagnostic = new DiagnosticWindow(_gaze);
                _diagnostic.Closed += (sender, args) => { _diagnostic = null; };
            }
            _diagnostic.Show();
            _diagnostic.Activate();
        }

        /// <summary>
        /// Called by WPF when the program closes.
        /// </summary>
        protected override void OnExit(ExitEventArgs e)
        {
            if (_extraInstance)
            {
                // Second Prunel: it started nothing, it touches nothing (above all not the
                // mouse buttons, which the first Prunel may be holding).
                _singleInstanceMutex.Dispose();
                base.OnExit(e);
                return;
            }

            MouseInjector.ReleaseAll();
            KeyboardInjector.ReleaseAll();
            // The call bell may be ringing: the Windows volume it raised comes back.
            ComputerBell.RestoreVolume();
            if (_keyboard != null)
            {
                _keyboard.Dispose();
            }
            if (_modes != null)
            {
                // The pending word usage counts of the keyboard are saved in the
                // personal dictionary.
                _modes.Keyboard.Stop();
                _modes.Stop();
            }
            if (_gaze != null)
            {
                _gaze.Dispose();
            }
            Log("Prunel stopping");
            if (_singleInstanceMutex != null)
            {
                _singleInstanceMutex.ReleaseMutex();
                _singleInstanceMutex.Dispose();
            }
            base.OnExit(e);
        }

        /// <summary>Maximum size of prunel.log (5 MB). Beyond it, the file becomes prunel.old.log.</summary>
        private const long MaxLogBytes = 5L * 1024 * 1024;

        // Several threads may write to the log at the same time: the lock makes them wait
        // for each other, so that two lines are never mixed up.
        private static readonly object LogLock = new object();

        // Current size of prunel.log in bytes (-1 = not measured yet).
        private static long _logBytes = -1;

        /// <summary>
        /// The Prunel version, for example "0.1.0". It comes from the &lt;Version&gt; of
        /// Prunel.csproj; the release workflow replaces it with the version being published.
        /// The build may add "+" and the commit identifier after it.
        /// </summary>
        internal static string Version
        {
            get
            {
                var attribute = typeof(App).Assembly
                    .GetCustomAttribute<AssemblyInformationalVersionAttribute>();
                return attribute != null ? attribute.InformationalVersion : "?";
            }
        }

        /// <summary>
        /// Writes an IMPORTANT message to the log: start and stop, errors, settings read or
        /// changed, eyetracker found or not... Always written.
        /// For frequent events (each mode, each action, each key...), use LogDetail.
        /// </summary>
        internal static void Log(string message)
        {
            Write(message);
        }

        /// <summary>
        /// Writes a DETAILED message to the log (frequent events, useful to track down a bug).
        /// Only written when the "Detailed log" setting is on: otherwise the log stays short.
        /// </summary>
        internal static void LogDetail(string message)
        {
            AppSettings settings = AppSettings.Current;
            if (settings != null && settings.DetailedLog)
            {
                Write(message);
            }
        }

        /// <summary>
        /// Writes one line, in two places:
        ///  1. the Visual Studio "Output" window (prefix [Prunel]);
        ///  2. the prunel.log file in %LOCALAPPDATA%\Prunel
        ///     (useful when the program is started without the debugger).
        /// When prunel.log reaches 5 MB, it is renamed prunel.old.log (replacing the previous
        /// one) and a new prunel.log starts: the log never fills the disk.
        /// Reminder: no gaze coordinates and no typed text in the log (see CONTRIBUTING.md).
        /// </summary>
        private static void Write(string message)
        {
            string line = DateTime.Now.ToString("HH:mm:ss.fff") + "  " + message;
            Debug.WriteLine("[Prunel] " + line);

            lock (LogLock)
            {
                try
                {
                    string folder = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Prunel");
                    Directory.CreateDirectory(folder);
                    string path = Path.Combine(folder, "prunel.log");
                    string text = line + Environment.NewLine;

                    if (_logBytes < 0)
                    {
                        _logBytes = File.Exists(path) ? new FileInfo(path).Length : 0;
                    }
                    if (_logBytes > 0 && _logBytes + text.Length > MaxLogBytes)
                    {
                        string oldPath = Path.Combine(folder, "prunel.old.log");
                        File.Delete(oldPath);   // does nothing if the file does not exist
                        File.Move(path, oldPath);
                        _logBytes = 0;
                    }

                    File.AppendAllText(path, text);
                    _logBytes += Encoding.UTF8.GetByteCount(text);
                }
                catch
                {
                    // The log must never crash the program itself:
                    // if writing fails, ignore it silently (the size is measured again next time).
                    _logBytes = -1;
                }
            }
        }
    }
}
