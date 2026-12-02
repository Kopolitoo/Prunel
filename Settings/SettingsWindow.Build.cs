using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Prunel
{
    /// <summary>
    /// Part of SettingsWindow: building the page (title, categories, tabs, setting rows,
    /// confirmation pages).
    /// </summary>
    internal sealed partial class SettingsWindow : Window
    {
        // ───────────────────────── Building the page ─────────────────────────

        private static AppSettings P
        {
            get { return AppSettings.Current; }
        }

        /// <summary>(Re)builds the whole page for the chosen tab.</summary>
        private void Build()
        {
            // An input in progress is confirmed before rebuilding everything.
            ConfirmInput();

            _content.Children.Clear();
            _targets.Clear();
            _frames.Clear();
            _preview = null;

            SettingsTab tab = SettingsCatalog.Tabs[_tab];

            // ── The title, at the top.
            TextBlock title = Text(Texts.Format("settings.title", tab.Label), 30, Soft, false);
            Place(title, LeftContent, 26);

            // ── The left column: the "collapsible" CATEGORIES.
            //    All four categories are visible; only the one holding the open tab shows its
            //    tabs, right below it and indented.
            //    At most 4 + 4 = 8 buttons (instead of 12 if all tabs were shown), hence taller
            //    buttons.
            BuildLeftColumn();

            // ── The content: the settings, or the "Défaut" confirmation, or the profile
            //    load confirmation.
            if (_naming)
            {
                BuildNamingPage();
            }
            else if (_quitConfirmation)
            {
                BuildQuitConfirmation();
            }
            else if (_calibrationConfirmation)
            {
                BuildCalibrationConfirmation();
            }
            else if (_confirmation)
            {
                BuildConfirmation(tab);
            }
            else if (_profileToConfirm != null)
            {
                BuildProfileConfirmation();
            }
            else if (_dictionaryToConfirm != null)
            {
                BuildDictionaryConfirmation();
            }
            else
            {
                // "Bell" tab: compact rows, to leave room for its "Test" button below them.
                double step = tab.Name == SettingsCatalog.ColorsTabName || tab.Name == SettingsCatalog.BellTabName
                            ? CompactStepRow
                            : tab.Name == DisplayTabName ? DisplayStepRow
                            : StepRow;
                // "Action choice" tab: its settings go below the "Configure the icons" button.
                double top = tab.Name == SettingsCatalog.IconsTabName ? IconsRowsTop : TopRow;
                for (int i = 0; i < tab.Settings.Count; i++)
                {
                    BuildRow(tab.Settings[i], top + i * step);
                }
                if (tab.Name == SettingsCatalog.GeneralTabName)
                {
                    BuildFileInfo(TopRow + tab.Settings.Count * StepRow);
                    BuildLanguageButton();
                    BuildQuitButton();
                }
                if (tab.Name == SettingsCatalog.PredictionTabName)
                {
                    BuildMyWordsButton(TopRow + tab.Settings.Count * StepRow);
                }
                if (tab.Name == DisplayTabName)
                {
                    BuildScreenInfo(TopRow + tab.Settings.Count * step);
                }
                if (tab.Name == SettingsCatalog.ColorsTabName)
                {
                    BuildCirclePreview(TopRow + tab.Settings.Count * step);
                }
                if (tab.Name == SettingsCatalog.BellTabName)
                {
                    BuildBellTab();
                }
                if (tab.Name == SettingsCatalog.AlexaTabName)
                {
                    BuildAlexaTab(TopRow + tab.Settings.Count * StepRow);
                }
                if (tab.Name == SettingsCatalog.IconsTabName)
                {
                    BuildIconsTab();
                }
                if (tab.Name == SettingsCatalog.ToolsTabName)
                {
                    BuildToolsTab();
                }
                if (tab.Name == SettingsCatalog.ProfilesTabName)
                {
                    BuildProfilesTab();
                }
                if (tab.Name == SettingsCatalog.AboutTabName)
                {
                    BuildAboutTab();
                }
            }

            // ── The right column: "Défaut" at the top, "Retour" in the middle of the edge.
            //    E72C = circular arrows (restore), E72B = back arrow.
            //    No "Défaut" for a tab with nothing to restore ("Outils", "Profils", "À propos"): a button
            //    that does nothing would be confusing.
            bool hasDefaults = tab.Settings.Count > 0 || tab.Name == SettingsCatalog.IconsTabName;
            if (hasDefaults)
            {
                AddTarget(RightLeft, 60, RightSide, RightSide, SymbolAndWord("", Texts.Get("settings.defaults")),
                             RequestDefaults, false, false);
            }
            //    "Retour" is easier to aim at: its gaze zone goes on up to the edge of the page
            //    and beyond it (issue #53).
            SettingTarget back = AddTarget(RightLeft, (PageHeight - RightSide) / 2, RightSide, RightSide,
                         SymbolAndWord("", Texts.Get("common.back")), RequestBack, false, false);
            back.StretchToRight(PageWidth + BeyondRightEdge, BackGrow);

            Version++;
        }

        /// <summary>
        /// The left column: the categories, and below the open category its tabs.
        ///
        /// Looking at another category opens it directly on its first tab (a single look, as
        /// before to change tab). Looking at the already open category does nothing. The open
        /// tab is framed as before; the open category has its symbol in colour.
        /// </summary>
        private void BuildLeftColumn()
        {
            int openCategory = SettingsCatalog.CategoryOf(_tab);
            List<int> openTabs = SettingsCatalog.TabsOf(openCategory);

            // Number of rows in the column: all categories + the tabs of the open category.
            // Rows share the page height, without exceeding the maximum height (140): with 10
            // rows (category "Interface" open, 6 tabs), each one is 80 high (+ 20 of gap).
            int rowCount = SettingsCatalog.Categories.Count + openTabs.Count;
            double step = Math.Min(TabMaxHeight + TabGap,
                                  (BottomTabs - TopTabs + TabGap) / Math.Max(1, rowCount));

            double y = TopTabs;
            for (int c = 0; c < SettingsCatalog.Categories.Count; c++)
            {
                SettingsCategory category = SettingsCatalog.Categories[c];
                bool open = c == openCategory;

                // The category: symbol (in colour if open) and name.
                UIElement categoryRow = RowColumn(category.Symbol, category.Label, open, 46, 36, 24);
                int categoryIndex = c;   // copy for the lambda below
                AddTarget(LeftTab, y, TabWidth, step - TabGap, categoryRow,
                             () => ChooseCategory(categoryIndex), false, false);
                y += step;

                if (!open)
                {
                    continue;
                }

                // The tabs of the open category, indented to the right (the indent shows they
                // "belong" to the category above).
                foreach (int tabIndex in openTabs)
                {
                    SettingsTab o = SettingsCatalog.Tabs[tabIndex];
                    UIElement tabRow = RowColumn(o.Symbol, o.Label, tabIndex == _tab, 34, 30, 14);
                    int num = tabIndex;   // copy for the lambda below
                    AddTarget(LeftTab + TabIndent, y, TabWidth - TabIndent, step - TabGap,
                                 tabRow, () => ChooseTab(num), false, tabIndex == _tab);
                    y += step;
                }
            }
        }

        /// <summary>
        /// The content of a left column button: a symbol then a name. Tabs have slightly
        /// smaller text and a shorter margin than categories, so that "Loupe, glisser" fits
        /// in the indented button.
        /// </summary>
        private static UIElement RowColumn(string symbol, string name, bool inColor,
                                              double symbolSize, double nameSize, double margin)
        {
            StackPanel row = new StackPanel();
            row.Orientation = Orientation.Horizontal;
            row.VerticalAlignment = VerticalAlignment.Center;
            row.Margin = new Thickness(margin, 0, 0, 0);
            TextBlock symbolBlock = Text(symbol, symbolSize, inColor ? SettingTarget.Accent : Soft, false);
            symbolBlock.FontFamily = new FontFamily(IconFont);
            symbolBlock.Width = symbolSize + 22;
            symbolBlock.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(symbolBlock);
            TextBlock nameBlock = Text(name, nameSize, White, true);
            nameBlock.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(nameBlock);
            return row;
        }

        /// <summary>A setting row: name and explanation, then the buttons.</summary>
        private void BuildRow(Setting setting, double top)
        {
            // The symbol of the setting (issue #165), in grey like the tabs, vertically centred
            // in the row height, in front of the name and explanation.
            TextBlock symbol = Text(setting.Symbol, RowSymbolSize, Soft, false);
            symbol.FontFamily = new FontFamily(IconFont);
            symbol.VerticalAlignment = VerticalAlignment.Center;
            Grid symbolFrame = new Grid();
            symbolFrame.Width = RowSymbolWidth;
            symbolFrame.Height = RowHeight;
            symbolFrame.Children.Add(symbol);
            Place(symbolFrame, LeftContent, top);

            // Name and explanation, vertically centred in the row height, after the symbol. A
            // long name goes onto two lines rather than under the buttons.
            double textWidth = LabelWidth - RowSymbolWidth;
            StackPanel center = new StackPanel();
            center.VerticalAlignment = VerticalAlignment.Center;
            TextBlock name = Text(setting.Name, 36, White, true);
            name.TextWrapping = TextWrapping.Wrap;
            center.Children.Add(name);
            TextBlock explanation = Text(setting.Explanation, 23, Soft, false);
            explanation.TextWrapping = TextWrapping.Wrap;
            explanation.Margin = new Thickness(0, 6, 0, 0);
            center.Children.Add(explanation);
            Grid textFrame = new Grid();
            textFrame.Width = textWidth;
            textFrame.Height = RowHeight;
            textFrame.Children.Add(center);
            Place(textFrame, LeftContent + RowSymbolWidth, top);

            double x = LeftContent + LabelWidth + Gap;
            double y = top + (RowHeight - SideButton) / 2;

            if (setting.Switch)
            {
                // A yes / no: a single big target; looking at it toggles the value.
                // SettingsMode blocks the target until the gaze leaves it: staying on it
                // therefore does not toggle the switch over and over.
                bool current = setting.ReadYesNo(P);
                // A small target (issue #161, user request: in every tab), no longer the width of
                // two choice buttons: easier to avoid while reading the page.
                AddTarget(x, top + (RowHeight - SwitchTargetHeight) / 2, SwitchTargetWidth, SwitchTargetHeight,
                          SwitchDrawing(current, current ? setting.RightWord : setting.WrongWord),
                          () => ChangeYesNo(setting, !current), false, false);
                return;
            }

            if (setting.YesNo)
            {
                // A choice between two words ("Directe" / "Relative"…): two buttons.
                bool val = setting.ReadYesNo(P);
                AddTarget(x, y, ChoiceWidth, SideButton, Word(setting.WrongWord, 42), () => ChangeYesNo(setting, false), false, !val);
                AddTarget(x + ChoiceWidth + Gap, y, ChoiceWidth, SideButton, Word(setting.RightWord, 42), () => ChangeYesNo(setting, true), false, val);
                return;
            }

            // "−" (U+2212, the true minus sign), the value, "+". For a number, both buttons
            // repeat. For a choice among words (circle colour...) they do not: one look = one
            // word further, so the gaze has time to see each word.
            bool repeat = !setting.IsChoice;
            AddTarget(x, y, SideButton, SideButton, Word("−", 72), () => ChangeNumber(setting, -1), repeat, false);
            AddTarget(x + SideButton + Gap + ValueWidth + Gap, y, SideButton, SideButton, Word("+", 72),
                         () => ChangeNumber(setting, +1), repeat, false);

            // The value: a frame that is NOT a gaze target. The caregiver clicks on it to type
            // a value on the keyboard.
            ValueFrame frame = new ValueFrame();
            // A word ("Bleu clair") is longer than a number: a bit smaller, so it fits.
            frame.Value = Text(setting.Text(P), setting.IsChoice ? 40 : 50, White, true);
            frame.Value.HorizontalAlignment = HorizontalAlignment.Center;
            AppSettings defaults = new AppSettings();
            TextBlock callbackFn = Text(Texts.Format("settings.defaultValue", setting.Text(defaults)), 20, Soft, false);
            callbackFn.HorizontalAlignment = HorizontalAlignment.Center;
            StackPanel display = new StackPanel();
            display.VerticalAlignment = VerticalAlignment.Center;
            display.Children.Add(frame.Value);
            display.Children.Add(callbackFn);
            frame.Display = display;

            frame.Border = new Border();
            frame.Border.Width = ValueWidth;
            frame.Border.Height = SideButton;
            frame.Border.CornerRadius = new CornerRadius(14);
            frame.Border.BorderThickness = new Thickness(2);
            frame.Border.BorderBrush = Border;
            frame.Border.Background = ValueBackground;
            frame.Border.Child = display;
            if (!setting.IsChoice)
            {
                // A number can be typed; a choice among words cannot (only "−" and "+").
                frame.Border.Cursor = Cursors.IBeam;
                frame.Border.ToolTip = Texts.Get("settings.typeValueTooltip");
                frame.Border.MouseLeftButtonUp += (s, e) =>
                {
                    StartInput(setting);
                    e.Handled = true;
                };
            }
            Place(frame.Border, x + SideButton + Gap, y);
            _frames[setting] = frame;
        }

        /// <summary>Name of the "Affichage" tab, below which the detected screen is recalled.</summary>
        private const string DisplayTabName = "tab.display";

        /// <summary>
        /// "Affichage" tab: the screen detected by Prunel (Windows resolution,
        /// scaling and text size), to check that the change was seen.
        /// </summary>
        private void BuildScreenInfo(double top)
        {
            StackPanel info = new StackPanel();
            info.Children.Add(Text(Texts.Get("settings.screenDetected"), 36, White, true));
            TextBlock description = Text(ScreenMetrics.Description(), 24, Soft, false);
            description.Margin = new Thickness(0, 6, 0, 0);
            info.Children.Add(description);
            info.Children.Add(Text(Texts.Get("settings.sizesInPercent"), 23, Soft, false));
            Place(info, LeftContent, top + 30);
        }

        // ───────────────────────── Preview of the circle ("Colours" tab) ─────────────────────────

        // Two panels: one dark, one light, as the circle is seen on dark and light pages.
        private const double PreviewWidth = 580;   // 2 × 580 + 40 stops before the right column (1700)
        // 4 rows of 164 from 92, then 10 of margin: 758 + 300 stays above the bottom (1080).
        private const double PreviewHeight = 300;
        private const double PreviewGap = 40;
        private static readonly Brush PreviewDark = Freeze(new SolidColorBrush(Color.FromRgb(0x20, 0x21, 0x24)));
        private static readonly Brush PreviewLight = Freeze(new SolidColorBrush(Color.FromRgb(0xF2, 0xF2, 0xF2)));
        private static readonly Brush PreviewDarkText = Freeze(new SolidColorBrush(Color.FromRgb(0x5F, 0x63, 0x68)));
        private static Brush RingBrush
        {
            get { return Palette.Green; }
        }

        /// <summary>
        /// The surface of the preview, or null if the shown tab has none. Redrawn after each
        /// change (RefreshPreview), without rebuilding the page.
        /// </summary>
        private Canvas _preview;

        /// <summary>
        /// "Colours" tab: a preview of the circle with the current settings (colour, thickness,
        /// contrast, and also its size), on a dark panel and on a light panel. In each panel:
        /// the movement circle on the left, the fixed gaze circle with a progress ring on the
        /// right. It is a picture only, not a gaze target.
        /// </summary>
        private void BuildCirclePreview(double top)
        {
            _preview = new Canvas();
            _preview.Width = 2 * PreviewWidth + PreviewGap;
            _preview.Height = PreviewHeight;
            _preview.IsHitTestVisible = false;
            Place(_preview, LeftContent, top + 10);
            RefreshPreview();
        }

        /// <summary>Draws the preview again with the current settings (if it is shown).</summary>
        private void RefreshPreview()
        {
            if (_preview == null)
            {
                return;
            }
            _preview.Children.Clear();
            AddPreviewPanel(0, PreviewDark, Soft);
            AddPreviewPanel(PreviewWidth + PreviewGap, PreviewLight, PreviewDarkText);
        }

        /// <summary>One panel of the preview, at "left" in the preview surface.</summary>
        private void AddPreviewPanel(double left, Brush background, Brush textColor)
        {
            // ClipToBounds: a very large circle (radius up to 23 % of the screen) is cut at the
            // edge of the panel instead of covering the rest of the page.
            Canvas panel = new Canvas();
            panel.Width = PreviewWidth;
            panel.Height = PreviewHeight;
            panel.Background = background;
            panel.ClipToBounds = true;
            Canvas.SetLeft(panel, left);
            Canvas.SetTop(panel, 0);
            _preview.Children.Add(panel);

            AppSettings p = P;
            // The page is 1080 units high whatever the screen: a length of the real screen is
            // converted with the page / screen ratio, so the preview has the real size.
            double radius = p.CircleRadiusPx * PageHeight / ScreenMetrics.HeightPixels;
            double units = PageHeight / ScreenMetrics.HeightUnits;   // ScreenMetrics.Units → page
            double centerY = (PreviewHeight - 40) / 2;

            AddPreviewCircle(panel, PreviewWidth / 4, centerY, radius, units, false);
            AddPreviewCircle(panel, PreviewWidth * 3 / 4, centerY, radius, units, true);

            AddPreviewLabel(panel, Texts.Get("settings.previewMovement"), PreviewWidth / 4, textColor);
            AddPreviewLabel(panel, Texts.Get("settings.previewFixed"), PreviewWidth * 3 / 4, textColor);
        }

        /// <summary>One circle of the preview, drawn like OverlayWindow.ShowCircle draws it.</summary>
        private static void AddPreviewCircle(Canvas panel, double x, double y, double radius,
                                             double units, bool fixedValue)
        {
            AppSettings p = P;
            CircleStyle style = CircleStyle.For(p, fixedValue, 1.0);

            Ellipse under = new Ellipse();
            under.Stroke = style.UnderBrush;
            under.StrokeThickness = ScreenMetrics.Units(style.UnderThickness) * units;
            under.Opacity = style.UnderOpacity;
            PlacePreviewEllipse(panel, under, x, y, radius + ScreenMetrics.Units(style.UnderOffset) * units);

            Ellipse circle = new Ellipse();
            circle.Stroke = style.TopBrush;
            circle.StrokeThickness = ScreenMetrics.Units(style.TopThickness) * units;
            circle.Opacity = style.TopOpacity;
            PlacePreviewEllipse(panel, circle, x, y, radius);

            if (fixedValue)
            {
                // The progress ring, two thirds of the way, as during a direct click.
                Path ring = new Path();
                ring.Stroke = RingBrush;
                ring.StrokeThickness = ScreenMetrics.Units(CircleStyle.RingThickness(p)) * units;
                ring.StrokeStartLineCap = PenLineCap.Round;
                ring.StrokeEndLineCap = PenLineCap.Round;
                ring.Data = OverlayWindow.ArcShape(new Point(x, y), radius, 0.66);
                panel.Children.Add(ring);
            }
        }

        private static void PlacePreviewEllipse(Canvas panel, Ellipse ellipse, double x, double y, double radius)
        {
            ellipse.Width = 2 * radius;
            ellipse.Height = 2 * radius;
            Canvas.SetLeft(ellipse, x - radius);
            Canvas.SetTop(ellipse, y - radius);
            panel.Children.Add(ellipse);
        }

        /// <summary>A small text centred under a circle of the preview, at the bottom of the panel.</summary>
        private static void AddPreviewLabel(Canvas panel, string text, double x, Brush color)
        {
            TextBlock label = Text(text, 22, color, false);
            label.Width = PreviewWidth / 2;
            label.TextAlignment = TextAlignment.Center;
            Canvas.SetLeft(label, x - PreviewWidth / 4);
            Canvas.SetTop(label, PreviewHeight - 36);
            panel.Children.Add(label);
        }

        /// <summary>Général tab: reminder of where the settings are saved.</summary>
        private void BuildFileInfo(double top)
        {
            StackPanel info = new StackPanel();
            info.Children.Add(Text(Texts.Get("settings.file"), 36, White, true));
            TextBlock path = Text(AppSettings.FilePath, 24, Soft, false);
            path.FontFamily = new FontFamily("Consolas");
            path.TextWrapping = TextWrapping.Wrap;
            path.Width = 1140;
            path.Margin = new Thickness(0, 6, 0, 0);
            info.Children.Add(path);
            info.Children.Add(Text(Texts.Get("settings.savedOnChange"), 23, Soft, false));
            Place(info, LeftContent, top + 30);
        }

        /// <summary>
        /// "Prediction" tab, below its row (issue #163, formerly in the "General" tab): a small
        /// "My words" button (460 × 90, small enough not to catch the gaze by mistake), then
        /// its explanation. It opens the list of the words added to the keyboard's personal
        /// dictionary (KeyboardListMode), to remove, fix or add some. E82D = dictionary.
        /// </summary>
        private void BuildMyWordsButton(double top)
        {
            AddTarget(LeftContent + 340, top + 60, 460, 90, SmallButton("\uE82D", Texts.Get("settings.myWords")),
                         () => Notify(MyWordsRequested), false, false);
            TextBlock explanation = Text(Texts.Get("settings.myWordsHelp"), 23, Soft, false);
            explanation.TextWrapping = TextWrapping.Wrap;
            explanation.Width = 1140;
            Place(explanation, LeftContent, top + 180);

            // Issue #164: three small buttons side by side, as in the "Alexa" tab, far below
            // "My words": export the dictionary, merge an exported one, replace with an exported
            // one. E74E = floppy disk, E8B5 = import, E72C = circular arrows. Then their help
            // and the message of the last button.
            double y = top + 290;
            AddTarget(LeftContent, y, 370, 90, SmallButton("\uE74E", Texts.Get("settings.dictionary.export")),
                         () => Notify(DictionaryExportRequested), false, false);
            AddTarget(LeftContent + 385, y, 370, 90, SmallButton("\uE8B5", Texts.Get("settings.dictionary.merge")),
                         () => RequestDictionaryList(false), false, false);
            AddTarget(LeftContent + 770, y, 370, 90, SmallButton("\uE72C", Texts.Get("settings.dictionary.replace")),
                         () => RequestDictionaryList(true), false, false);
            TextBlock help = Text(Texts.Format("settings.dictionary.help", DictionaryFiles.Folder), 23, Soft, false);
            help.TextWrapping = TextWrapping.Wrap;
            help.Width = 1140;
            Place(help, LeftContent, y + 110);
            BuildMessage();
        }

        /// <summary>"Merge" or "Replace": the mode opens the list of the exported dictionaries.</summary>
        private void RequestDictionaryList(bool replace)
        {
            ConfirmInput();
            Action<bool> subscribers = DictionaryListRequested;
            if (subscribers != null)
            {
                subscribers(replace);
            }
        }

        /// <summary>
        /// The question "Replace My words with …?" (issue #164), like the profile load
        /// question: "Yes" and "No" in the middle of the page. Below the question: the current
        /// dictionary is kept as an automatic backup first.
        /// </summary>
        private void BuildDictionaryConfirmation()
        {
            TextBlock question = Text(Texts.Format("settings.dictionary.replaceQuestion", _dictionaryToConfirm.DisplayName),
                                      40, White, true);
            question.TextWrapping = TextWrapping.Wrap;
            question.Width = 1140;
            Place(question, LeftContent, 260);

            TextBlock precision = Text(Texts.Format("settings.dictionary.replaceHelp", Texts.Get("dictionaries.backupName")),
                                       23, Soft, false);
            precision.TextWrapping = TextWrapping.Wrap;
            precision.Width = 1140;
            Place(precision, LeftContent, 380);

            AddTarget(640, 480, 300, SideButton, Word(Texts.Get("common.yes"), 42), ConfirmDictionary, false, false);
            AddTarget(1040, 480, 300, SideButton, Word(Texts.Get("common.no"), 42), CancelDictionary, false, false);
        }

        /// <summary>"Yes": the mode replaces the dictionary, then shows the message here.</summary>
        private void ConfirmDictionary()
        {
            FoundDictionary dictionary = _dictionaryToConfirm;
            _dictionaryToConfirm = null;
            Action<FoundDictionary> subscribers = DictionaryReplaceRequested;
            if (subscribers != null && dictionary != null)
            {
                subscribers(dictionary);
            }
            else
            {
                Build();
            }
        }

        /// <summary>"No": back to the "Prediction" tab, nothing changes.</summary>
        private void CancelDictionary()
        {
            App.LogDetail("Dictionaries: replace cancelled");
            _dictionaryToConfirm = null;
            Build();
        }

        /// <summary>
        /// "General" tab: a medium button with the interface language, below the settings
        /// file reminder (E774 = globe). Looking at it switches to the next language.
        /// </summary>
        private void BuildLanguageButton()
        {
            AddTarget(LeftContent + 55, 670, 460, 120, BigButton("\uE774", Texts.LanguageName),
                         NextLanguage, false, false);
            // Below the button: its message if there is one, otherwise the explanation.
            TextBlock explanation = string.IsNullOrEmpty(_message)
                ? Text(Texts.Get("settings.languageHelp"), 23, Soft, false)
                : Text(_message, 30, SettingTarget.Accent, true);
            explanation.TextWrapping = TextWrapping.Wrap;
            explanation.Width = 1140;
            Place(explanation, LeftContent, 830);
        }

        /// <summary>
        /// "Général" tab, at the very bottom of the page: a medium "Quitter Prunel" button
        /// (E7E8 = power button), against the right edge of the screen, in the bottom-right
        /// corner (nothing else there: "Défaut" is at the top, "Retour" in the middle). Quitting stays
        /// reachable here even when the main menu no longer shows its "Quitter" button
        /// (issue #147: customizable menu). Looking at it does not quit: it opens the question
        /// "Quitter Prunel ? Oui / Non" (see BuildQuitConfirmation), whose buttons are much
        /// higher up, so that keeping the gaze on the button never confirms.
        /// </summary>
        private void BuildQuitButton()
        {
            AddTarget(PageWidth - 460 - 20, 920, 460, 110, BigButton("\uE7E8", Texts.Get("menu.quit")),
                         RequestQuit, false, false);
        }

        /// <summary>
        /// "Bell" tab, below its four compact rows (they end at 92 + 3 × 164 + 160 = 744): a
        /// small "Test" button (issue #162), like the one of the "Alexa" tab, then the message
        /// of the button (870). Small, so that the gaze can rest on the page without ringing.
        /// E7ED = ringer.
        /// </summary>
        private void BuildBellTab()
        {
            AddTarget(LeftContent, 770, 370, 90, SmallButton("\uE7ED", Texts.Get("settings.bell.test")),
                         TestComputerBell, false, false);
            BuildMessage();
        }

        /// <summary>
        /// "Alexa" tab (call bell, part 2), below its yes / no row: what is filled in (token
        /// saved or not, device id), three small buttons "Paste the token", "Paste the device"
        /// and "Test", a short help, then the message of the last button.
        /// The token and the device are copied (Ctrl+C) from the Voice Monkey console in the
        /// browser, then pasted here with the gaze: no long typing. E77F = paste, E7F5 = speakers,
        /// E7ED = ringer.
        /// </summary>
        private void BuildAlexaTab(double top)
        {
            bool hasToken = !string.IsNullOrEmpty(P.VoiceMonkeyTokenProtected);
            string device = string.IsNullOrEmpty(P.VoiceMonkeyDevice) ? Texts.Get("settings.alexa.none") : P.VoiceMonkeyDevice;
            StackPanel state = new StackPanel();
            state.Children.Add(Text(Texts.Format("settings.alexa.token",
                                                 Texts.Get(hasToken ? "settings.alexa.tokenSaved" : "settings.alexa.none")),
                                    28, White, false));
            state.Children.Add(Text(Texts.Format("settings.alexa.device", device), 28, White, false));
            Place(state, LeftContent, top + 10);

            AddTarget(LeftContent, 500, 370, 120, SmallButton("\uE77F", Texts.Get("settings.alexa.pasteToken")),
                         PasteVoiceMonkeyToken, false, false);
            AddTarget(LeftContent + 385, 500, 370, 120, SmallButton("\uE7F5", Texts.Get("settings.alexa.pasteDevice")),
                         PasteVoiceMonkeyDevice, false, false);
            AddTarget(LeftContent + 770, 500, 370, 120, SmallButton("\uE7ED", Texts.Get("settings.alexa.test")),
                         TestAlexaBell, false, false);

            TextBlock help = Text(Texts.Get("settings.alexa.help"), 23, Soft, false);
            help.TextWrapping = TextWrapping.Wrap;
            help.Width = 1140;
            Place(help, LeftContent, 660);

            BuildMessage();
        }

        /// <summary>
        /// "Action choice" tab (formerly "Icônes"): an explanation, then a small button that
        /// opens the action choice icon configuration screen. Its settings come below
        /// (IconsRowsTop).
        /// </summary>
        private void BuildIconsTab()
        {
            StackPanel texts = new StackPanel();
            texts.Children.Add(Text(Texts.Get("settings.icons.title"), 36, White, true));
            TextBlock explanation = Text(
                Texts.Get("settings.icons.help"), 23, Soft, false);
            explanation.TextWrapping = TextWrapping.Wrap;
            explanation.Width = 1140;
            explanation.Margin = new Thickness(0, 6, 0, 0);
            texts.Children.Add(explanation);
            Place(texts, LeftContent, TopRow + 20);

            // A small button (user request): a big one was hard to avoid with the gaze while
            // reading the tab or using the settings below it. E71D = grid of squares.
            AddTarget(LeftContent + 340, 340, 460, 90,
                      SmallButton("\uE71D", Texts.Get("settings.icons.configure")),
                      RequestIconConfig, false, false);
        }

        /// <summary>
        /// "Outils" tab: two medium buttons one above the other, with a wide gap
        /// between them so that aiming at one does not activate the other. They are
        /// smaller than the other big buttons so that the gaze can rest on the tab
        /// without activating them by mistake (issue #57).
        ///   E890 = eye (Calibration), E9D9 = diagnostic (curve).
        /// Below the buttons: the possible message (calibration impossible…).
        /// </summary>
        private void BuildToolsTab()
        {
            StackPanel texts = new StackPanel();
            texts.Children.Add(Text(Texts.Get("tab.tools"), 36, White, true));
            TextBlock explanation = Text(
                Texts.Get("settings.tools.help"),
                23, Soft, false);
            explanation.TextWrapping = TextWrapping.Wrap;
            explanation.Width = 1140;
            explanation.Margin = new Thickness(0, 6, 0, 0);
            texts.Children.Add(explanation);
            Place(texts, LeftContent, TopRow + 20);

            AddTarget(LeftContent + 290, 340, 560, 120, BigButton("\uE890", Texts.Get("settings.tools.calibration")),
                         RequestCalibration, false, false);
            AddTarget(LeftContent + 290, 660, 560, 120, BigButton("\uE9D9", Texts.Get("settings.tools.diagnostic")),
                         () => Notify(DiagnosticRequested), false, false);

            BuildMessage();
        }

        /// <summary>
        /// "À propos" tab (issue #92): the name and version of Prunel, then two medium buttons on
        /// the left (same size and same wide gap as those of the "Outils" tab):
        ///   E774 = globe (website), E8A5 = document (user guide);
        /// on the right, the author's picture (chosen by him) with "Créé par Kopolito" and
        /// "avec l'aide de Claude, une IA d'Anthropic" below it.
        /// The addresses come from the language file: the French site and guide for French,
        /// the English ones for English (a new language can point to its own guide).
        /// Below the buttons: the possible message (browser impossible to open…).
        /// </summary>
        private void BuildAboutTab()
        {
            StackPanel texts = new StackPanel();
            texts.Children.Add(Text("Prunel", 36, White, true));
            texts.Children.Add(Text(Texts.Format("settings.about.version", ShortVersion(App.Version)), 30, White, false));
            TextBlock explanation = Text(Texts.Get("settings.about.help"), 23, Soft, false);
            explanation.TextWrapping = TextWrapping.Wrap;
            explanation.Width = 1140;
            explanation.Margin = new Thickness(0, 6, 0, 0);
            texts.Children.Add(explanation);
            Place(texts, LeftContent, TopRow + 20);

            string website = Texts.Get("settings.about.websiteUrl");
            string guide = Texts.Get("settings.about.guideUrl");
            AddTarget(LeftContent + 60, 380, 560, 120, BigButton("\uE774", Texts.Get("settings.about.website")),
                         () => RequestLink(website), false, false);
            AddTarget(LeftContent + 60, 680, 560, 120, BigButton("\uE8A5", Texts.Get("settings.about.guide")),
                         () => RequestLink(guide), false, false);

            BuildAuthor(LeftContent + 760, 380);

            BuildMessage();
        }

        /// <summary>
        /// The author's picture (300 × 300, rounded corners) and, below it, "Créé par Kopolito"
        /// and the help of Claude.
        /// The picture is built into Prunel.exe (Resources/Author.jpg, "Resource" in
        /// Prunel.csproj). It is only a picture: looking at it does nothing.
        /// </summary>
        private void BuildAuthor(double left, double top)
        {
            StackPanel author = new StackPanel();
            try
            {
                BitmapImage picture = new BitmapImage(new Uri("pack://application:,,,/Resources/Author.jpg"));
                Border frame = new Border();
                frame.Width = 300;
                frame.Height = 300;
                frame.CornerRadius = new CornerRadius(24);
                frame.Background = new ImageBrush(picture) { Stretch = Stretch.UniformToFill };
                author.Children.Add(frame);
            }
            catch (Exception ex)
            {
                // A missing picture must not prevent the settings from opening.
                App.Log("Settings: author picture not found: " + ex.Message);
            }
            TextBlock caption = Text(Texts.Format("settings.about.author", "Kopolito"), 26, Soft, false);
            caption.Width = 300;
            caption.TextAlignment = TextAlignment.Center;
            caption.Margin = new Thickness(0, 12, 0, 0);
            author.Children.Add(caption);
            // The help of Claude (the AI that wrote the code with him), mentioned at the
            // author's request, out of honesty.
            TextBlock helpedBy = Text(Texts.Get("settings.about.helpedBy"), 22, Soft, false);
            helpedBy.Width = 300;
            helpedBy.TextAlignment = TextAlignment.Center;
            helpedBy.TextWrapping = TextWrapping.Wrap;
            helpedBy.Margin = new Thickness(0, 4, 0, 0);
            author.Children.Add(helpedBy);
            Place(author, left, top);
        }

        /// <summary>
        /// The version without what the build may add after a "+" (the commit identifier):
        /// "0.5.0+1a2b3c4" → "0.5.0".
        /// </summary>
        private static string ShortVersion(string version)
        {
            int plus = version.IndexOf('+');
            return plus > 0 ? version.Substring(0, plus) : version;
        }

        /// <summary>Asks the mode to open an address in the browser (an input in progress is confirmed first).</summary>
        private void RequestLink(string url)
        {
            ConfirmInput();
            Action<string> subscribers = LinkRequested;
            if (subscribers != null)
            {
                subscribers(url);
            }
        }

        /// <summary>The tab's possible message (below the big buttons), in blue.</summary>
        private void BuildMessage()
        {
            if (!string.IsNullOrEmpty(_message))
            {
                TextBlock message = Text(_message, 30, SettingTarget.Accent, true);
                message.TextWrapping = TextWrapping.Wrap;
                message.Width = 1140;
                Place(message, LeftContent, 870);
            }
        }

        /// <summary>The content of a big button: a symbol on the left, then a word.</summary>
        private static UIElement BigButton(string symbol, string word)
        {
            StackPanel button = new StackPanel();
            button.Orientation = Orientation.Horizontal;
            button.HorizontalAlignment = HorizontalAlignment.Center;
            button.VerticalAlignment = VerticalAlignment.Center;
            TextBlock icon = Text(symbol, 60, White, false);
            icon.FontFamily = new FontFamily(IconFont);
            icon.VerticalAlignment = VerticalAlignment.Center;
            icon.Margin = new Thickness(0, 0, 30, 0);
            button.Children.Add(icon);
            TextBlock text = Text(word, 42, White, true);
            text.VerticalAlignment = VerticalAlignment.Center;
            button.Children.Add(text);
            return button;
        }

        /// <summary>
        /// Like BigButton, with a smaller symbol and word: for three buttons side by side
        /// ("Alexa" tab).
        /// </summary>
        private static UIElement SmallButton(string symbol, string word)
        {
            StackPanel button = new StackPanel();
            button.Orientation = Orientation.Horizontal;
            button.HorizontalAlignment = HorizontalAlignment.Center;
            button.VerticalAlignment = VerticalAlignment.Center;
            TextBlock icon = Text(symbol, 44, White, false);
            icon.FontFamily = new FontFamily(IconFont);
            icon.VerticalAlignment = VerticalAlignment.Center;
            icon.Margin = new Thickness(0, 0, 18, 0);
            button.Children.Add(icon);
            TextBlock text = Text(word, 30, White, true);
            text.VerticalAlignment = VerticalAlignment.Center;
            button.Children.Add(text);
            return button;
        }

        /// <summary>
        /// Notifies the mode (raises the given event, if it has subscribers). An input in
        /// progress is confirmed first.
        /// </summary>
        private void Notify(Action evt)
        {
            ConfirmInput();
            if (evt != null)
            {
                evt();
            }
        }

        private void RequestIconConfig()
        {
            ConfirmInput();
            Action subscribers = IconConfigRequested;
            if (subscribers != null)
            {
                subscribers();
            }
        }

        /// <summary>
        /// The "Défaut" confirmation. "Oui" and "Non" are in the middle of the page, far from
        /// the "Défaut" button (top right): confirmation never happens by simply keeping the
        /// gaze at the same place.
        /// </summary>
        private void BuildConfirmation(SettingsTab tab)
        {
            string questionText = tab.Name == SettingsCatalog.IconsTabName
                ? Texts.Get("settings.icons.defaultsQuestion")
                : Texts.Format("settings.defaultsQuestion", tab.Label);
            TextBlock question = Text(questionText, 40, White, true);
            question.TextWrapping = TextWrapping.Wrap;
            question.Width = 1140;
            Place(question, LeftContent, 300);

            AddTarget(640, 480, 300, SideButton, Word(Texts.Get("common.yes"), 42), () => RestoreDefaults(tab), false, false);
            AddTarget(1040, 480, 300, SideButton, Word(Texts.Get("common.no"), 42), CancelDefaults, false, false);
        }

        /// <summary>
        /// The question "Quitter Prunel ?" of the "Général" tab, at the same place and with the
        /// same "Oui" / "Non" buttons as the "Défaut" question: far above the "Quitter Prunel"
        /// button (bottom of the page).
        /// </summary>
        private void BuildQuitConfirmation()
        {
            TextBlock question = Text(Texts.Get("menu.quitQuestion"), 40, White, true);
            question.TextWrapping = TextWrapping.Wrap;
            question.Width = 1140;
            Place(question, LeftContent, 300);

            AddTarget(640, 480, 300, SideButton, Word(Texts.Get("common.yes"), 42), () => Notify(QuitRequested), false, false);
            AddTarget(1040, 480, 300, SideButton, Word(Texts.Get("common.no"), 42), CancelQuit, false, false);
        }

        /// <summary>
        /// The question "Lancer la calibration ?" (issue #187), with a warning: quitting the
        /// calibration before its end can block the gaze until the computer restarts.
        /// The "Oui" / "Non" buttons are well below the "Calibration" button (340 to 460), so
        /// that keeping the gaze where it was never confirms.
        /// </summary>
        private void BuildCalibrationConfirmation()
        {
            StackPanel texts = new StackPanel();
            TextBlock question = Text(Texts.Get("settings.tools.calibrationQuestion"), 40, White, true);
            question.TextWrapping = TextWrapping.Wrap;
            question.Width = 1140;
            texts.Children.Add(question);
            TextBlock warning = Text(Texts.Get("settings.tools.calibrationWarning"), 28, Soft, false);
            warning.TextWrapping = TextWrapping.Wrap;
            warning.Width = 1140;
            warning.Margin = new Thickness(0, 20, 0, 0);
            texts.Children.Add(warning);
            Place(texts, LeftContent, 300);

            AddTarget(640, 700, 300, SideButton, Word(Texts.Get("common.no"), 42), CancelCalibration, false, false);
            AddTarget(1140, 700, 300, SideButton, Word(Texts.Get("common.yes"), 42), ConfirmCalibration, false, false);
        }
    }
}
