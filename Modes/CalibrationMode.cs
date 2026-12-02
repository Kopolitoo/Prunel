using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace Prunel
{
    /// <summary>
    /// CALIBRATION MODE.
    ///
    /// We get here from the "Tools" tab of the settings, once the eyetracker calibration tool has
    /// been started (see Calibration.cs).
    /// During calibration, Prunel must do nothing: the overlay is empty, nothing follows
    /// the gaze (otherwise the circle would get in the way and a fixation on a calibration
    /// point could trigger an action).
    ///
    /// "Back to movement mode when the tool closes": the eyetracker does not tell us when it
    /// closes. We guess it this way:
    ///  1. just before the tool starts, SettingsMode notes all the windows shown on the screen
    ///     (WindowsShown). The tool's window is the first window that becomes active and was
    ///     NOT already shown, and does not belong to Prunel. Its program is remembered.
    ///     (Before issue #187, any other active window was taken: once, a game that became
    ///     active when the settings closed was taken for the tool, and Prunel stayed in this
    ///     mode, doing nothing.)
    ///  2. calibration is over when this program no longer shows any NEW window (one that
    ///     was not shown before the start). Watching the program, and not only the first
    ///     window, follows a tool that goes from one window to another.
    /// Then Prunel reconnects to the eyetracker (issue #187: after a calibration quit early,
    /// the measures sometimes did not come back) and returns to movement mode.
    /// Safety nets: if no window appears within [WindowWaitMs], or if calibration lasts more
    /// than [MaxDurationMs], we return to movement mode. Looking down below the screen
    /// always opens the menu, and the Escape key returns to movement mode. And if the gaze
    /// still does not come back, the ModeManager reconnects again (WatchGazeSilence).
    /// </summary>
    internal sealed class CalibrationMode : Mode
    {
        /// <summary>Maximum wait for the tool's window, in milliseconds.</summary>
        private const double WindowWaitMs = 15000;

        /// <summary>Maximum calibration duration, in milliseconds (5 minutes).</summary>
        private const double MaxDurationMs = 5 * 60 * 1000;

        private readonly HashSet<IntPtr> _shownBefore;
        private double _startMs;
        private IntPtr _toolWindow = IntPtr.Zero;
        private uint _toolProcess;
        private uint _myProcess;

        /// <summary>
        /// shownBefore: the windows shown just BEFORE the tool was started (noted by
        /// SettingsMode with WindowsShown). None of them is the tool's window.
        /// </summary>
        public CalibrationMode(HashSet<IntPtr> shownBefore)
        {
            _shownBefore = shownBefore ?? new HashSet<IntPtr>();
        }

        public override string Name
        {
            get { return "Calibration"; }
        }

        /// <summary>
        /// The screen changed: this mode carries on, because the eyetracker
        /// calibration must not be interrupted.
        /// </summary>
        public override bool AdaptToScreen()
        {
            return true;
        }

        /// <summary>
        /// Notes all the top-level windows shown right now (visible), whatever their program.
        /// Called by SettingsMode just before starting the tool.
        /// </summary>
        public static HashSet<IntPtr> WindowsShown()
        {
            HashSet<IntPtr> windows = new HashSet<IntPtr>();
            NativeMethods.EnumWindows((window, data) =>
            {
                if (NativeMethods.IsWindowVisible(window))
                {
                    windows.Add(window);
                }
                return true;
            }, IntPtr.Zero);
            return windows;
        }

        public override void Enter(GazeState gaze)
        {
            Manager.Layer.HideAll();
            _startMs = gaze.NowMs;
            _toolWindow = IntPtr.Zero;
            _toolProcess = 0;
            _myProcess = (uint)Process.GetCurrentProcess().Id;
        }

        public override void Update(GazeState gaze)
        {
            double elapsedMs = gaze.NowMs - _startMs;

            if (_toolWindow == IntPtr.Zero)
            {
                // 1. Wait for the tool's window: a NEW window that becomes active.
                IntPtr active = NativeMethods.GetForegroundWindow();
                if (active != IntPtr.Zero && !_shownBefore.Contains(active) && ProcessOf(active) != _myProcess)
                {
                    _toolWindow = active;
                    _toolProcess = ProcessOf(active);
                    App.Log("Calibration: tool window \"" + Title(active) + "\" (" + ProgramName(_toolProcess) + ")");
                }
                else if (elapsedMs > WindowWaitMs)
                {
                    BackToMovement("no tool window seen");
                }
                return;
            }

            // 2. Wait until the tool's program shows no new window any more.
            if (!ToolStillShown())
            {
                BackToMovement("tool closed");
            }
            else if (elapsedMs > MaxDurationMs)
            {
                BackToMovement("maximum duration exceeded");
            }
        }

        /// <summary>
        /// True if the tool's program still shows a window that was not shown before the
        /// start (the first one, or another one it opened since).
        /// </summary>
        private bool ToolStillShown()
        {
            if (NativeMethods.IsWindow(_toolWindow) && NativeMethods.IsWindowVisible(_toolWindow))
            {
                return true;
            }
            bool found = false;
            NativeMethods.EnumWindows((window, data) =>
            {
                if (NativeMethods.IsWindowVisible(window) && !_shownBefore.Contains(window) &&
                    ProcessOf(window) == _toolProcess)
                {
                    found = true;
                    _toolWindow = window;
                    App.LogDetail("Calibration: the tool goes on in window \"" + Title(window) + "\"");
                    return false;   // stop the enumeration
                }
                return true;
            }, IntPtr.Zero);
            return found;
        }

        /// <summary>
        /// Calibration is over: reconnect to the eyetracker (the measures sometimes did not
        /// come back after a calibration quit early, issue #187), then movement mode.
        /// </summary>
        private void BackToMovement(string reason)
        {
            App.Log("Calibration: " + reason + ", back to movement mode");
            Manager.ReconnectGaze("end of calibration");
            Manager.ChangeMode(new MovementMode());
        }

        /// <summary>The number of the program (process) a window belongs to.</summary>
        private static uint ProcessOf(IntPtr window)
        {
            uint process;
            NativeMethods.GetWindowThreadProcessId(window, out process);
            return process;
        }

        /// <summary>The name of a program, for the log ("?" if it cannot be read).</summary>
        private static string ProgramName(uint process)
        {
            try
            {
                using (Process p = Process.GetProcessById((int)process))
                {
                    return p.ProcessName;
                }
            }
            catch (Exception)
            {
                return "?";
            }
        }

        private static string Title(IntPtr window)
        {
            StringBuilder text = new StringBuilder(256);
            NativeMethods.GetWindowText(window, text, text.Capacity);
            return text.ToString();
        }
    }
}
