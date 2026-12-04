using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Prunel
{
    /// <summary>
    /// HOME MODE: the plugs, bulbs and 3D printers of the house, through "Maison", the
    /// home-control service of this computer (see HomeClient). It opens from the "Home" button of
    /// the shortcuts column of the menu (MenuShortcuts.Home).
    ///
    /// Three pages, with the layout of the keyboard lists (KeyboardListMode): black screen,
    /// rounded rectangle over three quarters of the screen, title, a line of explanation (or the
    /// last answer of Maison), a grid of big buttons, "Back" on the right of the screen.
    ///   - DEVICES: one button per device. At the bottom, "Consumption history" opens the history
    ///     page of Maison (graphs of the plugs that measure their power) in the browser. Plug: a switch (green border = on); looking at it
    ///     switches it. Its power is written under its name, when the plug measures it. Bulb:
    ///     opens its page. Printer: green border while printing; looking at it shows its status.
    ///     The plug that must never be switched off (protection "interdit") and a device that
    ///     does not answer are grayed: they never activate.
    ///   - BULB: On / Off, the brightness (10 to 100 %), and the colors. A brightness or a color
    ///     turns the bulb on (Maison does it). "Back" returns to the devices.
    ///   - QUESTION: Maison asks before some orders ("The plug uses 18 watts. Switch it off?"): the
    ///     question, with "Yes" on the left and "No" on the right, as for quitting Prunel. "Yes"
    ///     sends the order again, confirmed; "No" returns to the page we came from. Neither button
    ///     is at the place of the device that asked.
    ///
    /// The state is read again every few seconds while the page is open. The screen is redrawn
    /// only when a switch changes (a redraw makes the gaze leave the button before it can act
    /// again, which also prevents switching a plug twice); the watts are updated in place.
    ///
    /// The buttons that act on the house need the gaze twice as long as the usual delay
    /// (SlowFactor); Back and the page arrows keep the usual delay.
    ///
    /// Maison not started: the page says so, and keeps trying. The answers of Maison are in
    /// French (the service speaks French only). Nothing is written to the log but the orders
    /// (device and order, never a gaze position).
    /// </summary>
    internal sealed class HomeMode : Mode
    {
        private enum Page
        {
            Devices,
            Bulb,
            Question
        }

        /// <summary>A color button of the bulb page: its Maison name (the API value), its text key, its RGB.</summary>
        private struct BulbColor
        {
            public readonly string MaisonName;
            public readonly string TextKey;
            public readonly Color Rgb;

            public BulbColor(string maisonName, string textKey, byte r, byte g, byte b)
            {
                MaisonName = maisonName;
                TextKey = textKey;
                Rgb = Color.FromRgb(r, g, b);
            }
        }

        // The colors offered, with the names Maison understands (see its texte.py) and the same
        // RGB, so that the swatch looks like the light.
        private static readonly BulbColor[] Colors =
        {
            new BulbColor("blanc chaud", "home.color.warmWhite", 0xFF, 0xD8, 0xA0),
            new BulbColor("blanc", "home.color.white", 0xFF, 0xF4, 0xE6),
            new BulbColor("blanc froid", "home.color.coolWhite", 0xDD, 0xEE, 0xFF),
            new BulbColor("jaune", "home.color.yellow", 255, 210, 0),
            new BulbColor("orange", "home.color.orange", 255, 110, 0),
            new BulbColor("rouge", "home.color.red", 255, 0, 0),
            new BulbColor("rose", "home.color.pink", 255, 60, 150),
            new BulbColor("violet", "home.color.purple", 140, 0, 255),
            new BulbColor("bleu", "home.color.blue", 0, 60, 255),
            new BulbColor("bleu ciel", "home.color.skyBlue", 80, 170, 255),
            new BulbColor("turquoise", "home.color.turquoise", 0, 255, 180),
            new BulbColor("vert", "home.color.green", 0, 255, 0)
        };

        /// <summary>The brightness buttons of the bulb page, in %.</summary>
        private static readonly int[] Brightnesses = { 10, 25, 50, 75, 100 };

        /// <summary>Time between two readings of the state, in milliseconds.</summary>
        private const double RefreshMs = 3000;

        private const double ListRatio = 0.75;
        private const int DeviceColumns = 4;
        private const int DeviceRows = 3;
        private const int PerPage = DeviceColumns * DeviceRows;
        private const int BulbColumns = 6;

        /// <summary>
        /// The buttons that act on the house (devices, bulb settings, Yes / No) need the gaze
        /// twice as long as usual ([ActivationDelay] × SlowFactor): switching a plug by a glance
        /// must not happen (user request, 2026-12-04). Back and the page arrows keep the usual delay.
        /// </summary>
        private const double SlowFactor = 2;

        private static readonly Brush ListBackground = Freeze(new SolidColorBrush(Color.FromRgb(0x1E, 0x21, 0x26)));
        private static readonly Brush Soft = Freeze(new SolidColorBrush(Color.FromRgb(0x9A, 0xA3, 0xAD)));

        private readonly List<GazeButton> _buttons = new List<GazeButton>();
        private readonly List<Action> _actions = new List<Action>();
        private readonly HashSet<int> _fastButtons = new HashSet<int>();
        private readonly ButtonAimer _aimer;

        private Page _page = Page.Devices;
        private int _pageNumber;

        // The last state read (null = Maison did not answer, or not read yet).
        private HomeState _state;
        private bool _stateRead;

        // The bulb of the bulb page (its slug).
        private string _bulbSlug;

        // The question of Maison, and the order to send again if the answer is "Yes".
        private string _question;
        private string _questionSlug;
        private string _questionOrder;
        private string _questionValue;
        private Page _questionFrom;

        // The line under the title: the last answer of Maison (null = the usual explanation).
        private string _message;
        private bool _messageOk;

        // An order is on its way: the buttons wait.
        private bool _sending;

        // Reading of the state: on its way, and when it was last asked (gaze clock, ms).
        private bool _reading;
        private double _lastReadMs = double.NegativeInfinity;
        private double _nowMs;

        // What the screen shows (switches, online…): a change redraws it. See Signature.
        private string _shownSignature;

        // The power lines of the plugs, updated in place (slug → text under the button).
        private readonly Dictionary<string, TextBlock> _captions = new Dictionary<string, TextBlock>();

        private bool _toBuild;

        private Ellipse _gazeCircleBackground;
        private Ellipse _gazeCircle;
        private readonly Smoother _smoothed = new Smoother();
        private bool _gazeCirclePlaced;

        public HomeMode()
        {
            _aimer = new ButtonAimer(_buttons);
        }

        public override string Name
        {
            get { return Texts.Get("home.title"); }
        }

        public override void Enter(GazeState gaze)
        {
            OverlayWindow layer = Manager.Layer;
            layer.HideAll();
            layer.BringToFront();
            _nowMs = gaze.NowMs;
            _toBuild = true;
            Build();
            ReadState();
        }

        public override void Update(GazeState gaze)
        {
            _nowMs = gaze.NowMs;
            if (_toBuild)
            {
                Build();
                return;
            }

            if (!_reading && !_sending && _page != Page.Question && _nowMs - _lastReadMs >= RefreshMs)
            {
                ReadState();
            }

            AppSettings p = AppSettings.Current;
            double delay = _fastButtons.Contains(_aimer.Aimed)
                ? p.ActivationDelay : p.ActivationDelay * SlowFactor;
            int active = _aimer.Update(gaze, delay, false);
            if (active >= 0 && !_sending)
            {
                _actions[active]();
                return;
            }

            MoveGazeCircle(gaze, p);
        }

        public override bool AdaptToScreen()
        {
            _toBuild = true;
            return true;
        }

        public override void Quit()
        {
            Manager.Layer.HideChoiceScreen(true);
            Manager.Layer.ClearChoiceScreen();
            _buttons.Clear();
            _actions.Clear();
            _fastButtons.Clear();
            _captions.Clear();
            _gazeCircle = null;
            _gazeCircleBackground = null;
        }

        // ───────────────────────── Talking to Maison ─────────────────────────

        /// <summary>Reads the state; redraws the screen if a switch changed, else only the watts.</summary>
        private async void ReadState()
        {
            _reading = true;
            _lastReadMs = _nowMs;
            HomeState state = await HomeClient.GetStateAsync();
            _reading = false;
            _lastReadMs = _nowMs;
            if (Manager.CurrentMode != this)
            {
                return;
            }
            _state = state;
            _stateRead = true;
            if (Signature() != _shownSignature)
            {
                Build();
            }
            else
            {
                UpdateCaptions();
            }
        }

        /// <summary>Sends an order, then shows the answer (or asks the question of Maison).</summary>
        private async void Send(string slug, string order, string valueJson, bool confirmed)
        {
            App.Log("Home: " + slug + " " + order + (confirmed ? " (confirmed)" : ""));
            _sending = true;
            Page from = _page == Page.Question ? _questionFrom : _page;
            ShowMessage(Texts.Get("home.sending"), true);
            HomeReply reply = await HomeClient.SendAsync(slug, order, valueJson, confirmed);
            _sending = false;
            if (Manager.CurrentMode != this)
            {
                return;
            }
            if (reply == null)
            {
                _page = from;
                ShowMessage(Texts.Get("home.noAnswer"), false);
                return;
            }
            if (!string.IsNullOrEmpty(reply.Question) && !confirmed)
            {
                _question = reply.Question;
                _questionSlug = slug;
                _questionOrder = order;
                _questionValue = valueJson;
                _questionFrom = from;
                _page = Page.Question;
                _message = null;
                Build();
                return;
            }
            _page = from;
            ShowMessage(reply.Text, reply.Ok);
            ReadState();
        }

        /// <summary>A printer: its status, as a sentence of Maison.</summary>
        private async void AskPrinter(string slug)
        {
            App.Log("Home: status of printer " + slug);
            _sending = true;
            ShowMessage(Texts.Get("home.sending"), true);
            HomeReply reply = await HomeClient.PrinterStatusAsync(slug);
            _sending = false;
            if (Manager.CurrentMode != this)
            {
                return;
            }
            if (reply == null)
            {
                ShowMessage(Texts.Get("home.noAnswer"), false);
                return;
            }
            ShowMessage(reply.Text, reply.Ok);
        }

        // ───────────────────────── Actions ─────────────────────────

        /// <summary>"Back" or Escape (App.OnEscape): bulb → devices, question → "No", devices → movement mode.</summary>
        public void Back()
        {
            App.LogDetail(Name + ": back");
            if (_page == Page.Question)
            {
                AnswerNo();
            }
            else if (_page == Page.Bulb)
            {
                _page = Page.Devices;
                _message = null;
                Build();
            }
            else
            {
                Manager.ChangeMode(new MovementMode());
            }
        }

        /// <summary>
        /// Opens the consumption history of the plugs (a page of Maison) in the default browser,
        /// then goes back to movement mode to use it with the gaze.
        /// </summary>
        private void OpenHistory()
        {
            App.Log("Home: consumption history opened");
            try
            {
                System.Diagnostics.ProcessStartInfo start =
                    new System.Diagnostics.ProcessStartInfo(HomeClient.BaseUrl + "/historique");
                start.UseShellExecute = true;
                System.Diagnostics.Process.Start(start);
            }
            catch (Exception e)
            {
                App.Log("Home: the browser could not be opened (" + e.GetType().Name + ")");
                ShowMessage(Texts.Get("home.historyFailed"), false);
                return;
            }
            Manager.ChangeMode(new MovementMode());
        }

        private void OpenBulb(string slug)
        {
            _bulbSlug = slug;
            _page = Page.Bulb;
            _message = null;
            Build();
        }

        private void AnswerYes()
        {
            Send(_questionSlug, _questionOrder, _questionValue, true);
        }

        private void AnswerNo()
        {
            _page = _questionFrom;
            ShowMessage(Texts.Get("home.cancelled"), true);
        }

        private void ChangePage(int offset)
        {
            _pageNumber += offset;
            Build();
        }

        private void ShowMessage(string message, bool ok)
        {
            _message = message;
            _messageOk = ok;
            Build();
        }

        // ───────────────────────── State helpers ─────────────────────────

        /// <summary>
        /// What the screen shows, apart from the watts: the page, and for each device whether it
        /// answers and is on (and the brightness of the bulb of the bulb page).
        /// </summary>
        private string Signature()
        {
            StringBuilder s = new StringBuilder();
            s.Append(_page).Append('|').Append(_stateRead).Append('|').Append(_state != null);
            if (_state != null)
            {
                foreach (HomeDevice d in Devices())
                {
                    s.Append('|').Append(d.Slug).Append(d.Online).Append(d.On);
                    if (d.Slug == _bulbSlug)
                    {
                        s.Append(d.Brightness);
                    }
                }
                foreach (HomePrinter printer in Printers())
                {
                    s.Append('|').Append(printer.Slug).Append(printer.Online).Append(printer.Printing);
                }
            }
            return s.ToString();
        }

        private HomeDevice[] Devices()
        {
            return _state == null || _state.Devices == null ? new HomeDevice[0] : _state.Devices;
        }

        private HomePrinter[] Printers()
        {
            return _state == null || _state.Printers == null ? new HomePrinter[0] : _state.Printers;
        }

        private HomeDevice Bulb()
        {
            foreach (HomeDevice d in Devices())
            {
                if (d.Slug == _bulbSlug)
                {
                    return d;
                }
            }
            return null;
        }

        /// <summary>The line under a device: its power when the plug measures it, or why it is grayed.</summary>
        private static string Caption(HomeDevice d)
        {
            if (d.Online != true)
            {
                return Texts.Get("home.offline");
            }
            if (d.Watts.HasValue)
            {
                return Texts.Format("home.watts", d.Watts.Value.ToString("0.#", CultureInfo.CurrentCulture));
            }
            return "";
        }

        private void UpdateCaptions()
        {
            foreach (HomeDevice d in Devices())
            {
                TextBlock caption;
                if (d.Slug != null && _captions.TryGetValue(d.Slug, out caption))
                {
                    caption.Text = Caption(d);
                }
            }
        }

        // ───────────────────────── Building the screen ─────────────────────────

        private void Build()
        {
            OverlayWindow layer = Manager.Layer;
            if (!layer.Ready)
            {
                _toBuild = true;
                return;
            }
            _toBuild = false;
            if (_page == Page.Bulb && Bulb() == null && _stateRead)
            {
                // The bulb disappeared from Maison (configuration changed): back to the list.
                _page = Page.Devices;
            }

            AppSettings p = AppSettings.Current;
            double width = Manager.ScreenWidth;
            double height = Manager.ScreenHeight;
            double size = p.IconSizePx;
            double space = ActionChoiceLayout.Space;

            layer.PrepareChoiceScreen();
            Canvas screen = layer.ChoiceScreen;
            _buttons.Clear();
            _actions.Clear();
            _fastButtons.Clear();
            _captions.Clear();

            // ── The rounded rectangle, centered.
            double l = width * ListRatio;
            double h = height * ListRatio;
            double left = (width - l) / 2;
            double top = (height - h) / 2;
            double centerX = width / 2;
            Point corner = layer.ToWpf(left, top);
            Border frame = new Border();
            frame.Width = layer.LengthToWpf(l);
            frame.Height = layer.LengthToWpf(h);
            frame.CornerRadius = new CornerRadius(layer.LengthToWpf(size * 0.3));
            frame.Background = ListBackground;
            frame.BorderBrush = Palette.Text;
            frame.BorderThickness = new Thickness(ScreenMetrics.Units(2));
            Canvas.SetLeft(frame, corner.X);
            Canvas.SetTop(frame, corner.Y);
            screen.Children.Add(frame);

            double titleFont = size * 0.3 * ScreenMetrics.WindowsText;
            double nameFont = size * 0.2 * ScreenMetrics.WindowsText;

            // ── "Back", on the right of the screen, outside the rectangle (as in the lists).
            string backName = _page == Page.Devices ? Texts.Get("home.back") : Texts.Get("home.backToDevices");
            double rightMargin = width - (left + l);
            double xBack = left + l + rightMargin / 2;
            double yBack = height / 2;
            if (_page != Page.Question)
            {
                GazeButton back = new GazeButton("", null, backName);
                back.StretchToRightEdge(width);
                AddButton(layer, screen, back, Back, xBack, yBack, size, true);
                AddCenteredText(layer, screen, backName, xBack, yBack + size / 2 + nameFont * 0.4,
                                rightMargin - space / 2, nameFont, Soft, false);
            }

            double yTitle = top + size * 0.35;
            double yExplanation = yTitle + titleFont * 1.5;
            double yBottom = top + h - size / 2 - nameFont * 2.5;
            double gridTop = yExplanation + nameFont * 2.5;

            if (_page == Page.Question)
            {
                BuildQuestion(layer, screen, centerX, yTitle, l, top, h, size, titleFont, nameFont);
            }
            else if (_page == Page.Bulb)
            {
                HomeDevice bulb = Bulb();
                string title = bulb != null ? Capitalize(bulb.Name) : Texts.Get("home.title");
                AddCenteredText(layer, screen, title, centerX, yTitle, l, titleFont, Palette.Text, true);
                AddExplanation(layer, screen, Texts.Get("home.bulb.help"), centerX, yExplanation, l, nameFont);
                BuildBulb(layer, screen, bulb, centerX, l, gridTop, top + h - space, size, nameFont, space);
            }
            else
            {
                BuildDevices(layer, screen, centerX, l, yTitle, yExplanation, yBottom, gridTop,
                             size, titleFont, nameFont, space);
            }

            // The small gaze circle, added LAST to be on top of everything.
            _gazeCircleBackground = new Ellipse();
            _gazeCircleBackground.Stroke = Brushes.Black;
            _gazeCircleBackground.StrokeThickness = ScreenMetrics.Units(4);
            _gazeCircleBackground.Opacity = 0.6;
            _gazeCircleBackground.Visibility = Visibility.Collapsed;
            _gazeCircle = new Ellipse();
            _gazeCircle.Stroke = Palette.GazeGreen;
            _gazeCircle.StrokeThickness = ScreenMetrics.Units(2);
            _gazeCircle.Visibility = Visibility.Collapsed;
            screen.Children.Add(_gazeCircleBackground);
            screen.Children.Add(_gazeCircle);

            layer.ShowChoiceScreen();
            _shownSignature = Signature();

            // The buttons were just replaced: the one under the gaze waits for the gaze to leave
            // it (a plug is never switched twice by keeping looking at it).
            _aimer.ResetAndBlock();
        }

        private void BuildDevices(OverlayWindow layer, Canvas screen, double centerX, double l,
                                  double yTitle, double yExplanation, double yBottom, double gridTop,
                                  double size, double titleFont, double nameFont, double space)
        {
            HomeDevice[] devices = Devices();
            HomePrinter[] printers = Printers();
            int number = devices.Length + printers.Length;
            int pages = Math.Max(1, (number + PerPage - 1) / PerPage);
            _pageNumber = Math.Max(0, Math.Min(_pageNumber, pages - 1));

            string title = Texts.Get("home.title");
            if (pages > 1)
            {
                title += Texts.Format("list.pageOf", _pageNumber + 1, pages);
            }
            AddCenteredText(layer, screen, title, centerX, yTitle, l, titleFont, Palette.Text, true);
            AddExplanation(layer, screen, Texts.Get("home.help"), centerX, yExplanation, l, nameFont);

            // ── Previous page · Next page.
            double bottomStep = size + 2 * space;
            if (_pageNumber > 0)
            {
                AddButton(layer, screen, new GazeButton("", null, Texts.Get("list.previousPage")), () => ChangePage(-1),
                          centerX - bottomStep * 1.5, yBottom, size, true);
                AddCenteredText(layer, screen, Texts.Get("list.previousPage"), centerX - bottomStep * 1.5,
                                yBottom + size / 2 + nameFont * 0.4, bottomStep, nameFont, Soft, false);
            }
            if (_pageNumber < pages - 1)
            {
                AddButton(layer, screen, new GazeButton("", null, Texts.Get("list.nextPage")), () => ChangePage(1),
                          centerX + bottomStep * 1.5, yBottom, size, true);
                AddCenteredText(layer, screen, Texts.Get("list.nextPage"), centerX + bottomStep * 1.5,
                                yBottom + size / 2 + nameFont * 0.4, bottomStep, nameFont, Soft, false);
            }

            // ── Consumption history (E9D2 = area chart), between the page arrows: a web page of
            //    Maison, opened in the browser. It acts on nothing: usual delay.
            string historyName = Texts.Get("home.history");
            AddButton(layer, screen, new GazeButton("", null, historyName), OpenHistory,
                      centerX, yBottom, size, true);
            AddCenteredText(layer, screen, historyName, centerX, yBottom + size / 2 + nameFont * 0.4,
                            bottomStep * 1.6, nameFont, Soft, false);

            double gridBottom = yBottom - size / 2 - space / 2;
            int first = _pageNumber * PerPage;
            int inPage = Math.Max(0, Math.Min(PerPage, number - first));
            if (inPage == 0)
            {
                string empty = !_stateRead ? Texts.Get("home.reading")
                             : _state == null ? Texts.Format("home.notStarted", HomeClient.BaseUrl)
                             : Texts.Get("home.empty");
                AddCenteredText(layer, screen, empty, centerX, (gridTop + gridBottom) / 2 - nameFont,
                                l * 0.8, nameFont * 1.3, Soft, false);
                return;
            }

            int columns = Math.Min(inPage, DeviceColumns);
            int rows = (inPage + columns - 1) / columns;
            double stepX = l / columns;
            double stepY = Math.Max((gridBottom - gridTop) / rows, size + nameFont * 3 + space * 0.5);
            double yFirst = (gridTop + gridBottom) / 2 - (rows - 1) * stepY / 2 - nameFont * 1.5;

            for (int i = 0; i < inPage; i++)
            {
                int row = i / columns;
                int column = i % columns;
                int inRow = Math.Min(columns, inPage - row * columns);
                double x = centerX + (column - (inRow - 1) / 2.0) * stepX;
                double y = yFirst + row * stepY;
                int index = first + i;

                GazeButton button;
                Action action = null;
                string name;
                string caption;
                string slug;
                if (index < devices.Length)
                {
                    HomeDevice d = devices[index];   // copy for the functions below
                    slug = d.Slug;
                    name = Capitalize(d.Name);
                    caption = Caption(d);
                    // EA80 = light bulb, E7E8 = power button (a plug is a switch).
                    string symbol = d.IsBulb ? "" : "";
                    if (d.Online != true || d.Forbidden)
                    {
                        button = GazeButton.Unavailable(symbol, name);
                        if (d.Forbidden && d.Online == true)
                        {
                            caption = (caption.Length > 0 ? caption + " · " : "") + Texts.Get("home.forbidden");
                        }
                    }
                    else if (d.IsBulb)
                    {
                        button = new GazeButton(symbol, null, Texts.Format("home.openBulb", name));
                        button.SetLit(d.On == true);
                        action = () => OpenBulb(d.Slug);
                    }
                    else
                    {
                        button = new GazeButton(symbol, null, Texts.Format(d.On == true ? "home.switchOff" : "home.switchOn", name));
                        button.SetLit(d.On == true);
                        action = () => Send(d.Slug, "basculer", null, false);
                    }
                }
                else
                {
                    HomePrinter printer = printers[index - devices.Length];
                    slug = null;
                    name = Capitalize(printer.Name);
                    caption = printer.Printing == true && printer.Progress.HasValue
                        ? Texts.Format("home.printing", printer.Progress.Value.ToString("0", CultureInfo.CurrentCulture))
                        : "";
                    // E749 = printer. It can always be asked: Maison says if it is switched off.
                    button = new GazeButton("", null, Texts.Format("home.printerStatus", name));
                    button.SetLit(printer.Printing == true);
                    action = () => AskPrinter(printer.Slug);
                }

                AddButton(layer, screen, button, action ?? (() => { }), x, y, size);
                AddCenteredText(layer, screen, name, x, y + size / 2 + nameFont * 0.4,
                                stepX - space, nameFont, Palette.Text, false);
                TextBlock line = AddCenteredText(layer, screen, caption, x, y + size / 2 + nameFont * 1.7,
                                                 stepX - space, nameFont, Soft, false);
                if (slug != null)
                {
                    _captions[slug] = line;
                }
            }
        }

        /// <summary>The bulb page: On / Off and the brightness on the first row, the colors below.</summary>
        private void BuildBulb(OverlayWindow layer, Canvas screen, HomeDevice bulb, double centerX, double l,
                               double gridTop, double gridBottom, double size, double nameFont, double space)
        {
            if (bulb == null)
            {
                return;
            }
            string slug = bulb.Slug;
            bool on = bulb.On == true;
            int brightness = bulb.Brightness.HasValue ? (int)Math.Round(bulb.Brightness.Value) : -1;

            List<GazeButton> buttons = new List<GazeButton>();
            List<Action> actions = new List<Action>();
            List<string> names = new List<string>();

            // E7E8 = power button: the switch.
            GazeButton power = new GazeButton("", null, Texts.Get(on ? "home.bulb.off" : "home.bulb.on"));
            power.SetLit(on);
            buttons.Add(power);
            actions.Add(() => Send(slug, "basculer", null, false));
            names.Add(Texts.Get(on ? "home.bulb.off" : "home.bulb.on"));

            foreach (int value in Brightnesses)
            {
                int v = value;   // copy for the function below
                string text = v.ToString(CultureInfo.CurrentCulture) + " %";
                GazeButton button = GazeButton.Text(text, Texts.Format("home.bulb.brightness", text));
                button.SetLit(on && brightness == v);
                buttons.Add(button);
                actions.Add(() => Send(slug, "luminosite", v.ToString(CultureInfo.InvariantCulture), false));
                names.Add(Texts.Get("home.bulb.brightnessName"));
            }

            foreach (BulbColor color in Colors)
            {
                BulbColor c = color;   // copy for the function below
                string name = Texts.Get(c.TextKey);
                // E91F = full circle, in the color itself.
                GazeButton button = new GazeButton("", null, name);
                button.SetSymbolBrush(Freeze(new SolidColorBrush(c.Rgb)));
                buttons.Add(button);
                actions.Add(() => Send(slug, "couleur", "\"" + c.MaisonName + "\"", false));
                names.Add(name);
            }

            int n = buttons.Count;
            int columns = BulbColumns;
            int rows = (n + columns - 1) / columns;
            double stepX = l / columns;
            double stepY = Math.Max((gridBottom - gridTop) / rows, size + nameFont * 2 + space * 0.5);
            double yFirst = gridTop + stepY / 2 - nameFont;
            for (int i = 0; i < n; i++)
            {
                int row = i / columns;
                int column = i % columns;
                int inRow = Math.Min(columns, n - row * columns);
                double x = centerX + (column - (inRow - 1) / 2.0) * stepX;
                double y = yFirst + row * stepY;
                AddButton(layer, screen, buttons[i], actions[i], x, y, size);
                AddCenteredText(layer, screen, names[i], x, y + size / 2 + nameFont * 0.4,
                                stepX - space, nameFont, Palette.Text, false);
            }
        }

        /// <summary>The question of Maison: "Yes" on the left, "No" on the right, both under the question.</summary>
        private void BuildQuestion(OverlayWindow layer, Canvas screen, double centerX, double yTitle, double l,
                                   double top, double h, double size, double titleFont, double nameFont)
        {
            AddCenteredText(layer, screen, Texts.Get("home.title"), centerX, yTitle, l, titleFont, Palette.Text, true);
            double yQuestion = top + h * 0.3;
            AddCenteredText(layer, screen, _question, centerX, yQuestion, l * 0.85, titleFont, Palette.Text, false);

            // The buttons are twice as big, and far apart: this is a decision.
            double big = size * 1.5;
            double y = top + h * 0.65;
            double gap = l * 0.18;
            AddButton(layer, screen, new GazeButton("", null, Texts.Get("home.yes")), AnswerYes,
                      centerX - gap, y, big);
            AddCenteredText(layer, screen, Texts.Get("home.yes"), centerX - gap, y + big / 2 + nameFont * 0.4,
                            gap, nameFont * 1.2, Palette.Text, true);
            AddButton(layer, screen, new GazeButton("", null, Texts.Get("home.no")), AnswerNo,
                      centerX + gap, y, big);
            AddCenteredText(layer, screen, Texts.Get("home.no"), centerX + gap, y + big / 2 + nameFont * 0.4,
                            gap, nameFont * 1.2, Palette.Text, true);
        }

        /// <summary>The line under the title: the last answer of Maison, or the explanation.</summary>
        private void AddExplanation(OverlayWindow layer, Canvas screen, string help, double centerX, double y,
                                    double l, double nameFont)
        {
            string text = _message ?? help;
            Brush color = _message == null ? Soft : _messageOk ? Palette.GazeGreen : Brushes.Orange;
            AddCenteredText(layer, screen, text, centerX, y, l, nameFont, color, false);
        }

        // ───────────────────────── Small tools ─────────────────────────

        /// <summary>fast: the usual delay (Back, page arrows); otherwise twice as long (SlowFactor).</summary>
        private void AddButton(OverlayWindow layer, Canvas screen, GazeButton button, Action action,
                               double x, double y, double size, bool fast = false)
        {
            button.ZoneFactor = ActionChoiceMode.ZoneFactor;
            button.Place(layer, screen, x, y, size);
            if (fast)
            {
                _fastButtons.Add(_buttons.Count);
            }
            _buttons.Add(button);
            _actions.Add(action);
        }

        private static TextBlock AddCenteredText(OverlayWindow layer, Canvas screen, string text, double x, double y,
                                                 double width, double fontPixels, Brush color, bool bold)
        {
            TextBlock block = new TextBlock();
            block.Text = text ?? "";
            block.FontSize = layer.LengthToWpf(fontPixels);
            block.Foreground = color;
            block.FontFamily = new FontFamily("Segoe UI");
            block.TextWrapping = TextWrapping.Wrap;
            if (bold)
            {
                block.FontWeight = FontWeights.Bold;
            }
            block.Width = layer.LengthToWpf(width);
            block.TextAlignment = TextAlignment.Center;
            Point point = layer.ToWpf(x, y);
            Canvas.SetLeft(block, point.X - block.Width / 2);
            Canvas.SetTop(block, point.Y);
            screen.Children.Add(block);
            return block;
        }

        private static string Capitalize(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return "";
            }
            return char.ToUpper(name[0], CultureInfo.CurrentCulture) + name.Substring(1);
        }

        private void MoveGazeCircle(GazeState gaze, AppSettings p)
        {
            if (_gazeCircle == null || !gaze.Available)
            {
                return;
            }
            if (!_gazeCirclePlaced)
            {
                _smoothed.Place(gaze.XScreen, gaze.YScreen);
                _gazeCirclePlaced = true;
            }
            _smoothed.Follow(gaze.XScreen, gaze.YScreen, gaze.NowMs);

            OverlayWindow layer = Manager.Layer;
            Point center = layer.ToWpf(_smoothed.X, _smoothed.Y);
            double radius = layer.LengthToWpf(p.CircleRadiusPx / 2);
            PlaceEllipse(_gazeCircleBackground, center, radius);
            PlaceEllipse(_gazeCircle, center, radius);
        }

        private static void PlaceEllipse(Ellipse ellipse, Point center, double radius)
        {
            ellipse.Width = radius * 2;
            ellipse.Height = radius * 2;
            Canvas.SetLeft(ellipse, center.X - radius);
            Canvas.SetTop(ellipse, center.Y - radius);
            ellipse.Visibility = Visibility.Visible;
        }

        private static Brush Freeze(SolidColorBrush brush)
        {
            brush.Freeze();
            return brush;
        }
    }
}
