# Prunel architecture

*Version française : [architecture.fr.md](architecture.fr.md).*

*For developers. Users: see the [user guide](user-guide.md). Rules for contributors:
[CONTRIBUTING.md](../CONTRIBUTING.md).*

The "step N" and step names below refer to the roadmap of the specification (the order in
which features were added). They help to find the matching pull request in the history. The
code comments do not use them: they describe the code as it is now.

## How it works

- **Gaze**: the modes read the gaze through the `IGazeSource` interface, which any gaze source
  provides (`GazeSource` holds the shared part: clock, latest position, rate). The normal source,
  `EyetrackerGazeSource`, reads the gaze from the eyetracker engine (NuGet package
  `Tobii.Interaction` 0.7.3), about 30 samples per second, in screen pixels, including slightly
  off the screen (negative coordinates or coordinates larger than the screen). The gaze software
  supplied with the eyetracker (TD Control) is paused while Prunel runs.
- **Drawing**: `OverlayWindow` is a transparent window that covers the whole screen, always on
  top. Clicks go through it and it never takes the focus, so the window being used is never
  disturbed.
- **Acting**: Prunel moves the Windows cursor and injects clicks, wheel and keys itself
  (`SendInput`: `MouseInjector`, `WheelScroller`, `KeyboardInjector`).
- **Modes**: `Modes/ModeManager` knows the current mode and gives it the gaze about 60 times
  per second. Each mode is one class of the `Modes` folder (list below).
- **Texts**: every text shown to the user is in `Languages/*.json`, read with `Texts.Get` /
  `Texts.Format`.
- **Privacy**: gaze data is never saved (eyetracker licence) and typed text is never written to
  the log.

## Folders

The source code is grouped by topic. Every class stays in the `Prunel` namespace, whatever its
folder. The project file finds the `.cs` and `.xaml` files of every folder by itself.

The three biggest classes are "partial" classes: one class written in several files, named
`Class.Part.cs`. `AppSettings` (`.Icons`, `.Defaults`, `.File`), `SettingsWindow` (`.Build`,
`.Profiles`, `.Actions`) and `GazeKeyboard` (`.Actions`, `.InputBox`, `.Drawing`). The main file
(`AppSettings.cs`…) holds the fields and the explanation of the class.

| Folder | Contents |
|---|---|
| (root) | `App.xaml` (entry point: reads the settings, opens the overlay and the mode manager), `Prunel.csproj`, `app.manifest`, `app.uiaccess.manifest` |
| `Gaze` | reading the gaze and processing it: `IGazeSource`, `GazeSource`, `EyetrackerGazeSource`, `EyetrackerLoader`, `Calibration`, `GazeState`, `Smoother`, `FixationDetector`, `GazeStability` |
| `Modes` | one class per mode, and `ModeManager` |
| `Actions` | what the action choice offers: `ActionCatalog`, `ActionChoiceLayout`, `Modifiers`, `DragGesture` |
| `Typing` | the gaze keyboard and word prediction: `GazeKeyboard`, `KeyboardKey`, `KeyboardLayout`, `WordPredictor` |
| `Settings` | the settings file, profiles and settings window: `AppSettings`, `SettingsCatalog`, `SettingsProfiles`, `SettingsWindow`, `SettingTarget` |
| `Ui` | windows and gaze buttons: `OverlayWindow`, `DiagnosticWindow`, `CursorSampler`, `GazeButton`, `ButtonAimer`, `IGazeTarget`, `Texts`, `CircleColors`, `Palette`, `Cross` |
| `Bell` | the call bell: `IBell`, `BellRinger`, `ComputerBell`, `VoiceMonkeyBell`, `SecretStore` |
| `Platform` | calls to Windows: `NativeMethods`, `MouseInjector`, `KeyboardInjector`, `KeyboardHook`, `MouseClickHook`, `WheelScroller`, `CursorWaker`, `ScreenCapture`, `ScreenMetrics`, `WindowsStartup`, `UiAccess`, `SoundFeedback`, `WindowsVolume` |
| `Languages`, `Keyboards`, `Dictionaries` | data files copied next to `Prunel.exe` (texts, keyboard layouts, prediction dictionaries) |
| `Resources` | the program icon |
| `Install` | the installer of the full installation (UI access): `Prunel.iss` (Inno Setup) and `setup-certificate.ps1` |

## Eyetracker DLLs

The three Tobii DLLs (`Tobii.Interaction.Net.dll`, `Tobii.Interaction.Model.dll`,
`Tobii.EyeX.Client.dll`) are proprietary and are not shipped with Prunel. The NuGet package is
only used to compile (`ExcludeAssets="runtime;build"` in `Prunel.csproj`), and a build target
deletes any `Tobii.*.dll` from the output folder; the CI build fails if one is left.

At startup, `EyetrackerLoader` looks for them on the PC, in this order:

1. the `Eyetracker` subfolder next to `Prunel.exe`;
2. the installation folders of the manufacturer's software (`Program Files\Tobii`,
   `Program Files\Tobii Dynavox`);
3. the NuGet cache (`%USERPROFILE%\.nuget\packages\tobii.interaction\0.7.3`): on the PC where
   Prunel is compiled, there is nothing to do.

The .NET DLLs are given to .NET through the `AssemblyResolve` event; the native DLL is loaded
beforehand with `LoadLibrary`, in 32-bit. `EyetrackerGazeSource` uses the Tobii.Interaction types only in
`ConnectEyetracker`, so that Prunel starts even without these DLLs. The log notes where each
DLL was found. How a user gets them: see the [user guide](user-guide.md#eyetracker-files).

## Classes and modes

- `OverlayWindow`: the "overlay", a transparent window that covers the whole screen, always on
  top, that clicks go through and that never takes the focus. It draws the circle, the progress
  ring and the options icon. The circle's colour, thickness and reinforced contrast come from the
  settings ("Colours" tab); `CircleColors` holds the list of colours and their brushes.
- `Palette`: the bright colours of Prunel's own screens (white text, greens, blues, amber), in a
  day and a softer night version chosen by the "Night mode" setting. Screens read them when they
  draw, so a change shows at their next drawing.
- `Modes/ModeManager`: knows the current mode and switches from one mode to another; about 60
  times per second, it gives the gaze position (`GazeState`) to the current mode.
- `Modes/Mode`: base shared by all modes (`Enter`, `Update`, `Quit`).
- `Modes/MovementMode` (step 2, default mode): a smoothed circle follows the gaze; with **Mouse
  tracking**, the cursor follows it too. When the gaze stays still for `FixationDelay`, the mode
  switches to fixed gaze (without a progress ring: the ring is kept for buttons).
- Each mode receives the gaze position in `Enter(gaze)` to start, and takes the circle where it
  is drawn: no jump from one mode to the next, no default place.
- `Gaze/FixationDetector`: recognises a fixation. A sample is still if its speed stays under
  `MaxFixationSpeed` AND it stays within `FixationRadius` of the anchor point (the mean of the
  fixation's samples). It takes `FixationDelay` seconds of stillness, measured in real time. A
  single outlier sample is ignored.
- `Modes/FixedGazeMode`: the circle freezes (white border) with an options icon stuck to the side
  facing the centre of the screen, and the cursor goes to the fixed point. If `DirectClick` is on
  (off by default, "Fixation" tab of the settings), looking inside the circle for
  `DirectClickDelay` makes a left click; looking at the icon for `OptionsIconDelay` (0.3 s,
  shorter than the other buttons; the icon lights up with a light green flash) opens the action choice (or first the magnifier if
  `MagnifierBeforeAction` is `true` in `settings.json`); leaving the circle and the icon goes
  back to movement mode. After a click, a new fixation at the same place is not recognised until
  the gaze has left it (no bursts of clicks).
  The hover zone of the icon is 1.5 times larger than its drawing; near a corner of the screen,
  where the eyetracker is less precise, it grows gradually up to 2.5 times
  (`CornerIconZoneFactor`, issue #185), without taking space from the circle.
- `Modes/ActionChoiceMode` (step 3): the area around the cursor (a square of 2 × `CircleRadius`)
  is captured (`ScreenCapture`), then shown enlarged ×2 in the middle of a black screen, with a
  cross in place of the cursor. The photo is round (`Ui/RoundPhoto`, issue #143): the capture
  stays a square, only a disc centered on the cursor is shown, with P in the center of the screen;
  near an edge of the screen the square is shifted, and the disc is cut flat by that edge. Around it, a crown of eight slots, two per side of the picture:
  double click and left click (top), right click and left drag and drop (right), right drag and
  drop and magnifier (bottom), android drag and drop and scrolling (left, step 8). On the left
  edge of the screen, the three modifiers Ctrl, Shift, Alt (step 6), 60 px from the edge and
  60 px apart. An empty slot is drawn greyed with a "+". On the right, a "back" icon. A small
  circle (half of `CircleRadius`), above everything, shows where the gaze is. Looking at an icon
  for `ActivationDelay` activates it (progress ring). Before the click, the black screen is
  hidden and Prunel waits 60 ms for it to disappear; then back to movement mode. The double
  click waits `DoubleClickGap` (200 ms by default, "Delays" tab, `settings.json` version 18,
  issue #59) between its two clicks, kept 50 ms shorter than the Windows double-click time.
- `Modes/MagnifierMode` (step 5): refines the cursor position. The same area is captured, then
  shown enlarged ×`MagnifierZoom` (×4, i.e. 800 × 800 px) in the middle of a black screen; a
  small 50 px circle follows the gaze. The picture is round, like in the action choice
  (`RoundPhoto`), and only a fixation on the visible disc counts. When the gaze fixes on the picture (same detection as in
  movement mode), the point is brought back to real coordinates (offset divided by 4), the cursor
  is placed there and the action choice opens on that point. A 30 px gaze error is then only 7
  to 8 real pixels. The "back" icon (right) returns, doing nothing, to the mode it came from: the
  action choice, or movement mode when coming from fixed gaze. The fixation counts from the moment
  the picture appears, with no ignored zone: a small gaze move, or none, is enough (issue #91).
  Its delay is `MagnifierDelay` ("Magnifier, drag" tab, `settings.json` version 16), not
  `FixationDelay`: `FixationDetector` takes the delay to read in its constructor.
- Opening animation of the magnifier and of the action choice (issue #154, `OpeningAnimation`,
  "Action choice" tab, `settings.json` version 28, yes by default):
  `OverlayWindow.AnimateChoiceOpening`. `RoundPhoto.Add` puts the photo and its ring in one
  group; the group starts at scale 1 / zoom, shifted onto the real point P (it covers exactly
  what it shows), and grows to its place during 5/8 of `OpeningDuration` (issue #161, 0.4 s by
  default, 0.2 to 2 s, version 31: 250 ms; fast at first, slow at the end); then the other
  elements of the black screen (buttons, cross, gaze circle) fade in over the remaining 3/8
  (150 ms by default). Every yes / no switch of the settings now has a smaller target
  (`SwitchTargetWidth` × `SwitchTargetHeight`, 340 × 96 instead of 538 × 120). The
  modes ignore the gaze (buttons and fixation) until the end of the animation; only the small
  gaze circle moves. The animations ask for 144 frames per second (`Timeline.DesiredFrameRate`,
  60 by default in WPF) and the photo is cached by the graphics card while it moves
  (`BitmapCache`, removed at the end). Between the magnifier and the action choice (both ways, and the magnifier's
  "back"), the transition is smooth: `Ui/ScreenSnapshot` keeps a screenshot four times wider
  than the photo, handed from one mode to the other, so the black screen stays and no new photo
  is taken (no flash); the new photo starts where P was shown on the screen just left, at its
  zoom there. If the new photo does not fit in the snapshot, a new photo is taken as before.
- Background transparency of the magnifier and of the action choice (issue #155,
  `ChoiceBackgroundTransparency`, "Action choice" tab, 0 to 100 % by 10 %, 100 by default,
  `settings.json` version 29): `OverlayWindow.SetChoiceTransparency`, called by the two modes
  just after `PrepareChoiceScreen`, gives the black screen a black brush with that alpha (the
  opacity of `ChoiceScreen` itself is used by the fades, so the brush is changed, not the
  opacity). `PrepareChoiceScreen` puts the opaque black back for the other screens (icon
  configuration, keyboard lists). Photo, buttons and gaze circle stay opaque.
- Modifiers (step 6, `Modifiers`, `KeyboardInjector`): in the action choice, looking at "Ctrl",
  "Shift" or "Alt" turns it on (green border), a second look turns it off. The keys that are on
  are pressed just before the action and released just after (after the drop for a drag). They
  turn off after each action, and at each return to movement mode.
- Drag and drop (step 6): from the crown of the action choice, in three stages.
  1. `Modes/DragTargetMode`: the circle follows the gaze, a dotted white line starts from the
     starting point; a fixation chooses the end point. It counts from the entry, with no
     ignored zone: a gaze that stays where the crown icon was is enough (issue #179).
  2. `Modes/MagnifierMode`: the magnifier refines the end point. A small cross (`Ui/Cross`,
     shared with the action choice) marks the start point when it is on the visible photo
     (issue #170).
  3. `Modes/DragExecutionMode`: button pressed at the start, cursor moved to the end point in
     `DragDuration` (0.5 s), button released. For the **android** drag and drop, a pause of
     `AndroidPauseDuration` (1 s) separates the press from the movement (it replaces the long
     press).
  During stages 1 and 2, a "back" button on the right edge of the screen (vertically centred)
  cancels without pressing anything. `Actions/DragGesture` describes the current drag (start,
  button, pause).
- Hold a button (issue #126, `Modes/HoldButtonMode`): crown actions `HoldLeft` / `HoldRight`
  (not placed by default). The button is pressed on P, then the cursor follows the gaze like the
  direct game mouse (`GameSmoothing`, `GameCursorDeadZone`; violet button, `GazeButton.MarkAsGame`) until a short glance (0.05 s) at the
  "Release" button on the right edge (twice the icon size), Escape, a gaze lost for 1 s, or a
  gaze fixed (`FixationDetector`) for `HoldReleaseDelay` (issue #158, 1.5 s, 0 = off, "Pause" tab,
  `settings.json` version 30; green ring `ShowRing` from 20 % of the delay): the cursor is put on the fixated point, then `MovementMode(x, y)`
  ignores a new fixation there; `Quit` always releases the button and the modifiers.
- `GazeButton`: a button activated by gaze (symbol of the Windows font, badge, ring, label on
  hover), drawn on the overlay. It can be empty (greyed "+"), unavailable (its symbol, greyed) or
  lit (green border, for a switch).
- `ButtonAimer` (step 4): decides which button is looked at and when it activates; shared by the
  action choice and the menu. A gaze off the screen only aims at a target whose
  `ReachesOffScreen` is true: the "Back" buttons of the right edge, whose zone goes on to the
  edge and about 200 px (4K) beyond it (`GazeButton.StretchToRightEdge`,
  `SettingTarget.StretchToRight`, issue #53; also the gaze keyboard's Close, zone ×1.6).
- `Modes/MenuMode` (step 4): looking at the bottom, off the screen, for `MenuDelay` (0.5 s)
  opens a bar centred at the bottom of the screen (buttons only, no background, 100 px apart
  on a 4K screen: issue #54), only from the movement, pause and game modes
  (the `ModeManager` watches for it). The magnifier, the action choice and the drag and drop
  have their own "back" button. Buttons: Keyboard (the gaze keyboard, step 12) and Pause (or
  Resume when coming from pause), 200 px apart (`ClassicGap4K`); on its own near the
  bottom-left corner, Settings (`PlaceSettings`); on its own near the bottom-right corner,
  Shortcuts (step shortcuts-menu, switch,
  `_shortcuts`): it unfolds above it a column of shortcuts (`PlaceShortcuts`, labels on the
  left): Applications (Windows + Tab: Task View, issue #151, sent by `KeyboardInjector.TypeKey`, then
  movement mode), Game (or Quit game), Call, Mouse tracking (switch, green border when on).
  The column has four places (`Shortcut1` … `Shortcut4`, `settings.json` version 32, "Shortcuts"
  tab of the "Actions" category, issue #147), each holding a name of `Actions/MenuShortcuts`
  ("applications", "game", "bell", "mouseTracking", "quit", "home", or "none": skipped), built by
  `MenuMode.AddShortcut`; Quit asks "Yes" / "No" first; Home opens `HomeMode`.
  Unfolding is animated (`GazeButton.SlideFrom`, 300 ms, EaseOut): the buttons come out from
  under the Shortcuts button. The button and the column count as "in the bar". Looking
  outside the bar for `MenuCloseDelay` (1 s) closes it and goes back to the previous mode. A small circle shows where the gaze is.
- `Modes/HomeMode` and `Home/HomeClient` (step home-control): "Home" button of the shortcuts
  column. The plugs, bulbs and 3D printers, through **Maison**, a separate local service (Python)
  on `http://127.0.0.1:8765` (fixed address, this computer only, no proxy). `HomeClient`: one
  `HttpClient` (8 s timeout); `GET /etat` (state), `POST /appareils/{slug}/{order}` (order
  `basculer`, `luminosite`, `couleur`, body `{"valeur": …, "confirme": true}`),
  `POST /imprimantes/{slug}/etat`; every POST carries `X-Maison: 1` (Maison refuses a POST
  without it, so a web page cannot send orders). JSON read with `DataContractJsonSerializer`
  (`HomeState`, `HomeDevice`, `HomePrinter`, `HomeReply`; the member names are Maison's, in
  French). Maison absent or too slow: `null`, never an exception. `HomeMode` has the layout of
  `KeyboardListMode` and three pages: devices (4 × 3 grid, paged; plug = switch, bulb → bulb
  page, printer → its status), bulb (On / Off, 5 brightnesses, 12 colors sent by their Maison
  name; swatch = `GazeButton.SetSymbolBrush`), question (Maison's `confirmation`: "Yes" left,
  "No" right, the order is sent again with `confirme`). The state is read every 3 s; the screen
  is rebuilt only when the `Signature` (page, online, on/off) changes, the watts are updated in
  place, so that a refresh does not reset the gaze on a button (`ButtonAimer.ResetAndBlock`
  after a rebuild also prevents switching a plug twice). Grayed (`GazeButton.Unavailable`): a
  device that does not answer, and protection `interdit` (the computer's plug, refused by Maison
  anyway). Buttons acting on the house need `ActivationDelay` × 2 (`SlowFactor`); Back and the
  page arrows (`_fastButtons`) the usual delay. "Consumption history" (bottom of the devices page, usual delay) opens
  `http://127.0.0.1:8765/historique` in the default browser (`Process.Start`, shell execute),
  then movement mode. Escape = Back (`App.OnEscape`). Maison's sentences are shown as they are (French).
- `Modes/SettingsMode` and `SettingsWindow` (step 7): "Settings" button of the menu. A
  full-screen window, black background, with four collapsible categories on the left: Gaze
  (Gaze, Fixation, Delays), Actions (Magnifier, drag, Scroll, Action choice, Shortcuts, Bell, Alexa), Display (Display,
  Keyboard, Game) and System (General, Profiles, Tools, About). The General tab has, in the bottom-right corner, a "Quit Prunel" button then the question "Quit Prunel?" (`BuildQuitConfirmation`); "Yes" calls `SettingsMode.QuitPrunel`, which closes Prunel (Quit left the menu on 2026-11-26). The "About" tab (issue #92) shows the version
  (`App.Version`), the author's picture (`Resources/Author.jpg`, built into the exe) and two
  buttons whose addresses come from the language file; `SettingsMode.OpenLink` opens them in
  the default browser and goes back to movement mode. Only the open category shows its tabs,
  below it and indented; looking at another category opens it on its first tab (list in
  `SettingsCatalog`). Each setting: a grey symbol (issue #165, `SettingsCatalog.SymbolOf`, gear
  by default), its name (on two lines if long), an explanation, then "−", the value, "+" (or a
  rounded switch for a yes / no: looking at it toggles it). Keeping the gaze on "−" or "+"
  repeats the change every 0.4 s. "Default" (top right) resets the values of the shown tab, after
  confirmation; "Back" (middle of the right edge) or Escape goes back to movement mode. Numbers
  are shown with a point (0.16). The caregiver can click a value to type it (Enter confirms,
  Escape cancels; point or comma accepted). Each change is applied at once and saved. Unlike the
  overlay, this window accepts the mouse and the keyboard. `IGazeTarget` lets the `ButtonAimer`
  aim at its targets.
- Single instance (step 7, `App`): if Prunel is already running, a second start closes at once,
  without showing anything, and notes it in the log. Since issue #187, it first sets a named
  `EventWaitHandle` ("Local\Prunel-Repair"); the running Prunel waits for it on a background
  thread and repairs itself (`RepairFromSecondLaunch`: buttons and keys released, gaze
  reconnected, movement mode, overlay to the front).
- Gaze watchdog (issue #187, `ModeManager.WatchGazeSilence`): no measure for 8 s (outside
  calibration mode) → `IGazeSource.Reconnect` (Dispose then Start, as at startup), again after
  10, 20, 30 s, then every minute, every five minutes after ten attempts. Only "reconnecting"
  and "measures back" are logged, never a position.
- `WindowsStartup` (step 7): the `StartWithWindows` option (General tab) adds Prunel to the
  Windows startup list (registry, `HKEY_CURRENT_USER\...\Run`), without administrator rights:
  administrator windows still ignore its clicks.
- `Modes/ScrollMode` (step 8): "Scroll" action of the crown. The white circle stays fixed on
  the cursor. Gaze inside the circle: nothing scrolls (dead zone). Gaze above, below, right or
  left: the window under the cursor scrolls in that direction (Windows mouse wheel, one direction
  at a time), from `StartScrollSpeed` (0.5 notch/s by default, issue #183: before, the speed was
  0 at the edge and the gaze had to go a bit too far) as soon as the gaze leaves the circle,
  faster as the gaze gets further from the circle, up to `MaxScrollSpeed` (5 notches/s
  by default) six `CircleRadius` beyond the edge (three before issue #125). Gentle start (issue #52): the speed follows a
  curve with the distance (squared: slow near the circle) and each start begins at 20 % of the
  part above the start speed,
  reaching 100 % in 1.5 s. A small green arc on the circle shows the
  direction. Nothing scrolls during the first 0.4 s, unless the gaze has been inside the circle
  (on entry the gaze is still on the crown icon), nor when the gaze is lost, more than 200 px off the screen (a gaze slightly off the screen counts, to widen the
  speed range), or on the "back" button (right edge, centred), which goes back to movement mode.
  Looking off the screen on the right for 1 s also goes back to movement mode (issue #51); nothing
  scrolls there.
  Ctrl on in the action choice: Ctrl + wheel (zoom). Fine scrolling (small wheel amounts, up to
  once per frame, and a smoothed speed that rises and falls gently); on entering, Prunel
  activates the window under the cursor (without clicking), so there is no need to click before
  scrolling. "Scroll" tab: option "Scroll inactive windows" (yes by default), which sets the
  Windows option of the same name (`WheelScroller`, applied at startup and at each change).
- `Platform/SoundFeedback` (step sound-feedback): optional short sound when a button activates.
  `ButtonAimer` plays it at each activation (its `Sound` property: `Button` by default, `Key` for
  the gaze keyboard), `FixedGazeMode` for the options icon. Two settings in the "Sound" tab,
  `KeySound` and `ButtonSound` (no by default). The two sounds are small WAVs computed in memory
  and played with `System.Media.SoundPlayer` (in .NET Framework, no extra library).
- `Bell/` (step call-bell): the call bell of the menu ("Call" button, `MenuMode`, in the
  classic bar and the keyboard bar, not in the pause bar: user's choice). `IBell` is one kind of
  bell (`Name`, `IsOn`, `RingAsync`, which returns a `Task<bool>` so that a later network bell
  answers without blocking the gaze). `BellRinger.RingAllAsync` rings all the bells that are on,
  each on its own side, and ignores a new call for 5 s. `ComputerBell`: a "ding-dong" computed in
  memory (WAV built by `SoundFeedback.ToWav`) and played with `SoundPlayer`; settings
  `ComputerBell`, `BellDuration`, `BellVolume` ("Bell" tab, settings version 24; its "Test" button,
  `SettingsWindow.BuildBellTab`, rings `ComputerBell` directly, without `BellRinger`, issue #162). While it rings,
  `SoundFeedback` keeps quiet (Windows plays one `SoundPlayer` sound at a time).
  `BellWindowsVolume` (80 %, 0 = off, version 26): `ComputerBell` raises the Windows volume to
  it and unmutes while ringing, then puts the original volume back (`Platform/WindowsVolume`:
  Core Audio `IAudioEndpointVolume` through COM interop, no library; also on exit, `App.OnExit`).
  `VoiceMonkeyBell` (part 2): `POST https://api-v3.voicemonkey.io/trigger` with
  `Authorization: Bearer <token>` and `{"device": "<id>"}`, through one shared `HttpClient`
  (framework reference `System.Net.Http`, 10 s timeout); success = 2xx and `"success": true`; HTTP 401 / 404 / 429
  give a message (`LastErrorKey`). Settings `AlexaBell`, `VoiceMonkeyDevice`,
  `VoiceMonkeyTokenProtected` (version 25), "Alexa" tab (`SettingsWindow.BuildAlexaTab`: paste
  token, paste device from the clipboard, Test). `SecretStore` encrypts the token with DPAPI
  (`ProtectedData`, `CurrentUser`, framework reference `System.Security`); profiles keep the
  current token and device. If every bell that is on fails and the computer bell is off,
  `BellRinger` rings the computer bell instead (`BellResult.Fallback`).
- `Modes/IconConfigMode` (step 10): "Action choice" tab of the settings, "Configure the icons" button.
  Same layout as the action choice (`ActionChoiceLayout`, shared by both modes), with a grey
  disc in place of the picture. The fourteen slots (eight of the crown, three modifiers on the
  left, Copy / Cut / Paste at the top) carry a badge: a red "−" on an assigned icon (looking at
  it removes the action), a green "+" on an empty slot (looking at it opens a list, in a
  rounded rectangle three quarters of the screen wide, with all the actions of the same group and
  "Cancel"; an action can be placed several times). Each change is saved in `settings.json`
  (lists `CrownIcons`, `ModifierIcons`, `UtilityIcons`, version 6; "" = empty slot); "Default"
  in the "Action choice" tab restores the original layout. In the action choice, an empty slot is greyed
  and does nothing. "Back" or Escape goes back to the "Action choice" tab. List of the actions:
  `ActionCatalog`.
- `Modes/GameMode` (step 9): "Game" button of the menu. Nothing is drawn; the user clicks
  with an external switch or voice recognition. `GameMouse` "direct" (default, for Mindball
  Play): the cursor follows the gaze like movement mode with mouse tracking, with its own
  `GameSmoothing` and its own anti-jitter `GameCursorDeadZone` (issue #124; settings v27 copies
  `CursorDeadZone` into it). `GameMouse` "relative" (untested): mouse movements for games that read raw
  input, either "tracking" or "gamepad" (`GameRelative`, `GameSensitivity`). The menu opens
  from this mode ("Quit the game").
- `Modes/PauseMode` (step 4): nothing follows the gaze any more; only the menu can still open
  ("Resume" button). **Automatic pause** (step auto-pause): `ModeManager.WatchAutoPause`
  starts `PauseMode(true)` when the gaze is lost (no recent measure) for `AutoPauseDelay`
  (10 s) in movement or fixed gaze mode only; a gaze below or beside the screen does not
  count. This pause shows a round "Resume" button in the middle of the screen (on the
  drag-and-drop surface, free during the pause), which goes back to movement mode. Settings
  `AutoPause` (yes) and `AutoPauseDelay`, "Pause" tab of the "Gaze" category (`settings.json`
  version 17).
- `EyetrackerLoader`: finds and loads the eyetracker DLLs (Tobii.Interaction) at startup; they
  are not shipped with Prunel (see "Installation"). The .NET DLLs are given to .NET through the
  `AssemblyResolve` event; the native DLL is loaded beforehand with `LoadLibrary`, in 32-bit.
  `EyetrackerGazeSource` uses the Tobii.Interaction types only in `ConnectEyetracker`, so that Prunel
  starts even without these DLLs.
- `Modes/CalibrationMode` and `Calibration` (step 4): "Calibration" button of the "Tools" tab of
  the settings (with "Diagnostic"). They start the eyetracker calibration tool and wait for its
  window to close before going back to movement mode. The exact name of the command could not be
  checked: the log notes what was found and tried. Since issue #187, the windows shown before the
  start are noted (`EnumWindows`): the tool's window is a NEW window that becomes active, and
  calibration ends when the tool's program shows no new window any more; then the gaze is
  reconnected.
- `KeyboardHook` (step 4): the **Escape** key goes back to movement mode from any mode, for the
  caregiver. The key also reaches the active program normally. Since step 12, in movement mode,
  it closes the gaze keyboard; the "Esc" key of the gaze keyboard, simulated by Prunel, is
  ignored by the hook (it only goes to the application): Prunel marks its own simulated keys
  (`dwExtraInfo`). Since issue #51, an Escape simulated by other software (Dragon, by voice)
  counts like the real key. In scroll mode and when the gaze keyboard is open, Prunel KEEPS
  Escape (press and release): the other programs do not receive it (`KeepEscape`).
- `MouseClickHook` (issue #96): while the gaze keyboard is open, a low-level mouse hook
  (`WH_MOUSE_LL`) tells it about every mouse button press, wherever it comes from (gaze click
  by Prunel, click said to voice recognition, real mouse). It only observes: the click goes on
  normally. The keyboard then forgets the current word and the previous word, because the text
  cursor may now be in another field: the next letter starts a new word. In the same way,
  `KeyboardHook` reports every key that does not come from Prunel (real keyboard, Dragon:
  arrows, Delete, dictated text…), except the modifier keys alone (`OtherKeyPressed`).
- Gaze keyboard (step 12, `GazeKeyboard`, `KeyboardKey`, `KeyboardLayout`): "Keyboard" button of
  the menu, or "Keyboard" action of the action choice (a left click on P gives the focus to the aimed field and places the text cursor
  there, then the keyboard opens, or stays open if it already is: issue #133; not placed by
  default: put it in place of another one in the icon configuration screen). A keyboard on the
  lower half of the screen (`KeyboardHeight`), above everything, without reserving space or
  taking the focus. Its five pages (letters, accents, 123.!, symbols and navigation, F1 to F12)
  come from a file of the `Keyboards` folder (`en-qwerty.json`, `fr-azerty.json`), read again at
  each opening: a key can be changed without recompiling (format explained in
  `KeyboardLayout.cs`). Gaze on the keyboard: the cursor does not move, the circle is hidden, the
  looked-at key lights up (with a thin light blue outline that fades in; a single gaze sample is
  enough, against two for the other buttons) then flashes green and acts after `KeyDelay`
  (0.6 s); keeping the gaze on it types it again (`KeyRepeat`). Gaze elsewhere: normal movement
  mode (coming back from fixed gaze straight onto a key: the key is not blocked and acts after
  `KeyDelay`, issue #189); the keyboard is hidden during the magnifier, the action choice, the settings, the
  pause… and comes back afterwards. Text sent as Unicode (accents work whatever the Windows
  keyboard layout), special keys and shortcuts as real keys. Shift (one letter), Caps Lock,
  Ctrl, Alt, Win (for the next key); automatic capital after ".", "?", "!" (`AutoCapitalize`).
  "⌫ ABC" deletes the current word (or Ctrl + Backspace). Keyboard menu bar (gaze below the
  screen, which then replaces the usual bar): Up / down (keyboard at the top of the screen,
  position remembered: `KeyboardAtTop`), Size (cycles Custom → Small 60 % → Large 100 %, remembered in
  `KeyboardSizeChoice`; Custom is `KeyboardSize`, set in the settings from 30 to 100 % by 5 %
  steps; width and height together, keyboard centred; `EffectiveKeyboardSize` gives the size
  drawn; `settings.json` version 22, issue #107), Transparency (0, 25, 50 or 75 % of
  the backgrounds: keyboard, keys and input box; labels, hover and green flash stay opaque:
  `KeyboardTransparency`, `settings.json` version 15, issue #55), Pause. When it opens, the keyboard at
  the bottom slides up above it (and back down). Closing: button on the right above the keyboard
  (below it if the keyboard is at the top), 120 px away from it on a 4K screen (`CloseGap4K`,
  issue #56) so it is not triggered by mistake, keyboard bar, or Escape. Tab is a real tab: its width
  (2 or 4 spaces) is set in the software being typed in. Typed text is never written to the log.
  Settings: "Keyboard" tab of the settings (`settings.json` version 9).
- Word prediction (step 13, `WordPredictor`): the three boxes at the top of the keyboard suggest
  the three most likely words that start with the current word (letters typed since the last
  space, punctuation, Enter, Tab, arrow, mouse click or key from outside Prunel), ignoring accents and case ("ete" suggests "été"). If
  what is typed is already a known word, it is in the 1st box: looking at it just writes the
  space after it. Looking at a box writes the whole word followed by a space (no space after the
  French elided forms "l'", "qu'"…); the word keeps the starting capital. Ranking: frequency in
  the dictionary + 20 per use, divided by `LengthPenalty` for each letter still to type (short
  words first, issue #71; setting "Short words first", "Prediction" tab, 1.3 by default, 1.0 to
  2.0, `settings.json` version 21, issue #122). An unknown word of 2 characters or more shows in the 1st box with a
  "+" (amber): looking at it adds it to the personal dictionary. A number (digits and hyphens
  only, such as "2026") never gets a "+"; a word mixing letters and digits ("mp3") does (issue #61). Files: `Dictionaries/<language>.txt`
  (copied next to Prunel.exe, read in the background at startup) and
  `%APPDATA%\Prunel\personal-dictionary.json` (added words and usage counts; never in the
  repository), saved after each addition and, for the usage counts, once a minute and at
  closing. Next word: Prunel remembers the pairs of words written one after the other ("I" →
  "am"); right after a space, the boxes suggest the words that most often followed the previous
  word, and while typing these words move ahead (+ 200 per time). The dictionaries have no
  pairs: these suggestions appear as sentences are written. Punctuation or a line end breaks
  the link.
- English keyboard (step clavier-anglais): `Keyboards/en-qwerty.json` ("English QWERTY",
  QWERTY letters, accents page É,Ü,Ñ) and the dictionary `Dictionaries/en.txt` (about 62,000
  words taken from FrequencyWords, OpenSubtitles 2018 subtitles, filtered by the en_US Hunspell
  spelling dictionary; the contractions "don't", "I'm"… have an estimated frequency). The French
  dictionary `Dictionaries/fr.txt` has about 125,000 words taken from Lexique 3.83. The
  dictionary follows the INTERFACE language ("Language" button of the settings), not the layout:
  the "Keyboard layout" button only changes the keys. A dictionary whose first line is
  `#apostropheInWord` (English) keeps an apostrophe after a letter inside the word ("don'"
  suggests "don't"); otherwise (French) the apostrophe ends the elided word ("l'"). A new
  installation starts with the English keyboard; an older settings file (before version 10)
  keeps the French keyboard.
- Keyboard options (step 14, `KeyboardListMode`): two more buttons in the keyboard bar, and a
  "My words" button in the settings (Prediction tab since issue #163, General tab before). "Input box" (switch, green border,
  `InputBox`): a band above the keys shows the last typed words (a plain preview: the text
  always goes to the software; it empties when the text cursor may have moved: arrow, Tab,
  shortcut, click elsewhere). "Keyboard layout": list of the layouts of the `Keyboards` folder
  (green border = the one in use); the choice is remembered (`KeyboardLayout`). "My words"
  (Prediction tab of the settings): list of the words added with "+", in pages of 12; looking at a
  word removes it from the personal dictionary (with its usage counts and pairs).
  `settings.json` version 10. Issue #163: two more buttons at the bottom of the list. "Fix
  words" switches the list to a pencil per word; looking at one, like "Add a word", opens
  `SettingsMode.ForWord`: the settings on the Prediction tab with the profile name page reused
  as a word page (`SettingsWindow.StartWordPage`, gaze keyboard, max 40 characters).
  "Save" calls `WordPredictor.SaveWord`: one word with a letter and no space; a fix moves the
  usage count and pairs to the new word (`MoveLearning`), merged into it if it is already
  known. A word to remove needs twice `ActivationDelay` (`RemoveDelayFactor`).
  Issue #164 (`Typing/DictionaryFiles`): "Export", "Merge", "Replace" in the Prediction tab.
  Export writes `WordPredictor.ExportTo` (same JSON as `personal-dictionary.json`) to
  `Documents\Prunel\Dictionaries\Dictionary <date>.json`. Merge and Replace open
  `KeyboardListMode.ForDictionaries` (kind `Dictionaries`); Merge calls `ImportFrom(path, false)`
  at once (added words unless known, usage counts and pairs added up), Replace comes back to
  `SettingsMode.ForDictionary` for "Yes / No", then exports the current dictionary to
  `auto-backup.json` and calls `ImportFrom(path, true)` (cleared first). An unreadable file
  changes nothing. Saving or cancelling goes back to the list (green message "Word added" / "Word
  fixed").
- The overlay puts itself back above all windows twice per second.
- `app.manifest`: declares Prunel "DPI aware", so that the gaze, the cursor and the drawing use
  the same pixels, even with a Windows scaling of 125 % or 150 %.
- `app.uiaccess.manifest` (step `ui-access`): same manifest with `uiAccess="true"`, used only by
  the "full installation" build (`dotnet build -p:UiAccess=true`). "UI access" puts the gaze
  circle above the Start menu and lets clicks and keys reach windows started as administrator.
  Windows starts such a program only if it is signed by a trusted certificate and installed in
  `C:\Program Files`, so Visual Studio keeps `app.manifest`; only the installer ships. The automatic
  build checks that the two manifests differ only by `uiAccess`. `UiAccess.IsActive()` writes
  "UI access: yes" or "no" to the log at startup. The installer (step `installer`) ships this build:
  `Install/Prunel.iss` makes `Prunel-<version>-setup.exe` with
  [Inno Setup](https://jrsoftware.org/isinfo.php) 6, a build tool only (`make-setup.ps1` in
  `.github/scripts` installs it on the GitHub machine if needed). The installer copies the build
  to `C:\Program Files\Prunel`, runs `setup-certificate.ps1`, which signs it with a certificate
  made on the user's computer (its private key deleted right after), and adds a Start menu
  shortcut and an entry in "Settings > Apps" of Windows. Its uninstaller removes the certificate
  and the "Start with Windows" entry. It starts Prunel with ShellExecute (flag `shellexec`):
  CreateProcess refuses a program with UI access (error 740). Its texts are in the `.iss` file
  (French or English, from the Windows language), not in `Languages/`, because Prunel is not
  running then.

## Settings file

All settings are in the `AppSettings` class (file `AppSettings.cs`) and saved in
`%APPDATA%\Prunel\settings.json`, created at the first start with the default values of the
specification. It can be opened with Notepad (decimal numbers with a point: `0.3`), then Prunel
restarted. An unreadable file is set aside (`settings.json.unreadable`) and replaced by the
default values.
Former name: Prunel was called GazeBar up to version 0.2.0. `FormerName.Migrate`
(`Settings/FormerName.cs`), called at startup before the first log line, renames
`%APPDATA%\GazeBar`, `%LOCALAPPDATA%\GazeBar` and `Documents\GazeBar` to `Prunel` when the new
folder does not exist yet (a copy if the move is refused). `WindowsStartup` removes the old
`GazeBar` value of the Run key, and the installer (same `AppId`) moves to
`Program Files\Prunel` and deletes `Program Files\GazeBar`.
`FileVersion` (currently 26) says which version wrote the file: an older file is converted at
startup (see the list of versions at the top of `AppSettings.cs`). The settings window lists its
tabs and settings in `SettingsCatalog.cs`.

Since step 11 (`ScreenMetrics.cs`), sizes are in **% of the screen height** and no longer in
pixels: `CircleRadius` 8.8 (190 px in 4K, 95 px in 1920 × 1080), `IconSize` 5.6,
`FixationRadius` 1.4, `CursorDeadZone` 0.4, `MaxFixationSpeed` 42 (%/s). An older file
(version 6) is converted once, by dividing the pixels by 21.6 (values tuned on a screen 2160 px
high). `InterfaceSize` (75, 100, 125 or 150 %, "Display" tab) enlarges or shrinks everything
that is drawn, except the gaze settings. The overlay texts also follow the Windows text size
(Accessibility). Changes of resolution, scaling and text size are detected while Prunel runs.

### Settings profiles

Step 15, `SettingsProfiles.cs`. "Profiles" tab of the settings (System
category). "Save the current settings" opens a name page: a text box already holding a dated
name (`Settings YYYY-MM-DD HHhMM`, in the interface language) that the user can keep or replace
with the gaze keyboard, shown for this input; "Save" (or Enter) copies the settings to
`Documents\Prunel\Profiles\<name>.json` (if the name exists, a question asks before replacing
it), "Cancel" saves nothing. The caregiver can rename or delete these files in File Explorer. "Load a profile"
shows the `.json` files of this folder as large buttons (the most recent first, 12 per page);
after "Yes", the current settings are kept in "Automatic backup" (file `auto-backup.json`,
replaced at each load, to go back with the eyes), then the profile is applied at once and saved
in `settings.json`. A profile from an older version is converted like `settings.json` at
startup. "Start with Windows" and "Detailed log" do not change (settings of the computer), nor
does the interface language or the personal dictionary.

### Interface language

Step langues-socle, `Texts.cs`. Every displayed text is in language
files, in the `Languages` folder copied next to Prunel.exe (`Languages/en.json`,
`Languages/fr.json`). Each text has a key (`"menu.settings": "Settings"`); `{0}`, `{1}` are
replaced by values. English is the reference language (step langue-anglais): it is the language
of a new installation, and a text missing from the chosen language is taken in English (the
missing key is noted in the log); an older settings file (before version 12) keeps French. The
"Language" button (General tab) switches to the next language of the folder and redraws the page
at once; the choice is the `Language` setting (`settings.json` version 12). It also chooses the
word prediction dictionary (see "English keyboard" below).
To add a language: copy `en.json` to `xx.json` and translate the values (never the keys).

## Log and diagnostic

- Log: `%LOCALAPPDATA%\Prunel\prunel.log`. `App.Log` writes the important events and the
  errors (always); `App.LogDetail` writes the frequent events (modes, actions, keys, menu…)
  only when the "Detailed log" setting is on. At 5 MB the file becomes `prunel.old.log` and a
  new one starts. Never write gaze coordinates or typed text to the log.
- `DiagnosticWindow` ("Tools" tab of the settings) shows the cursor and the gaze live;
  `CursorSampler` (1000 reads per second) only runs while this window is open.
- `GazeStability` (folder `Gaze`), shown in the Diagnostic window, counts how steady the gaze is
  in three bands of the screen (agitation, steps too fast for the fixation, losses, off screen).
  It keeps only counters, never a position, and forgets everything when the window closes.

## Build check (CI)

`.github/workflows/build.yml` compiles Prunel on Windows for every pull request and every push
to `main`. `.github/scripts/check-data-files.ps1` checks that the keyboard and language JSON
files are valid and that every language has the same keys and `{n}` placeholders as `en.json`.
For a pull request, the build keeps the compiled files ("artifacts") for 14 days at most:
`.github/workflows/cleanup-artifacts.yml` deletes them as soon as the pull request is merged or
closed. `.github/workflows/cleanup-runs.yml` deletes, every Sunday, the workflow runs (with
their logs) older than 30 days, except those of `release.yml`.

`.github/workflows/release.yml`, started by hand, builds a version with the number typed
(`-p:Version=…`, which replaces `<Version>` of `Prunel.csproj`) with UI access, checks that no
eyetracker DLL and no personal file is in the folder to ship, makes the installer and prepares a
draft GitHub release with it. `App.Version` reads the number back (assembly informational version) for the
log.
