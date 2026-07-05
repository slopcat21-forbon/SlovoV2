using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using SlovoV2.Services;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for StyleSettingsDialog.xaml
    /// </summary>
    public partial class StyleSettingsDialog : Window
    {
        // --- Properties for the selected style ---
        public string SelectedFontFamily { get; private set; } = "Georgia";
        public double SelectedFontSize { get; private set; } = 14;
        public double SelectedIndent { get; private set; } = 0;
        public double SelectedFirstLineIndent { get; private set; } = 0;
        public TextAlignment SelectedAlignment { get; private set; } = TextAlignment.Left;
        public double SelectedLineSpacing { get; private set; } = 1.5;
        public string SelectedFontWeight { get; private set; } = "Normal";
        public string SelectedFontStyle { get; private set; } = "Normal";

        // Which style tab is active: "Normal", "Heading", "Epigraph"
        private string _activeStyle = "Normal";

        // Reference to the loaded settings (for saving defaults)
        private StyleSettings _currentSettings;

        public StyleSettingsDialog(string currentFont, double currentSize,
            double currentIndent, double currentFirstLineIndent,
            TextAlignment currentAlignment, double currentLineSpacing)
        {
            InitializeComponent();
            WindowStateService.Restore(this);

            _currentSettings = StyleSettings.LoadFromFile();

            // Subscribe to style radio buttons
            NormalStyleRadio.Checked += (_, _) => SwitchToStyle("Normal");
            HeadingStyleRadio.Checked += (_, _) => SwitchToStyle("Heading");
            EpigraphStyleRadio.Checked += (_, _) => SwitchToStyle("Epigraph");

            // Load the Normal style values initially
            LoadStyleToUI("Normal");

            // Subscribe to changes for live preview
            FontFamilyCombo.SelectionChanged += (_, _) => UpdatePreview();
            FontSizeCombo.SelectionChanged += (_, _) => UpdatePreview();
            IndentCombo.SelectionChanged += (_, _) => UpdatePreview();
            FirstLineIndentCombo.SelectionChanged += (_, _) => UpdatePreview();
            AlignmentCombo.SelectionChanged += (_, _) => UpdatePreview();
            LineSpacingCombo.SelectionChanged += (_, _) => UpdatePreview();
            FontWeightCombo.SelectionChanged += (_, _) => UpdatePreview();
            FontStyleCombo.SelectionChanged += (_, _) => UpdatePreview();

            // Also update preview when the editable text loses focus
            FontFamilyCombo.LostFocus += (_, _) => UpdatePreview();
            FontSizeCombo.LostFocus += (_, _) => UpdatePreview();
            IndentCombo.LostFocus += (_, _) => UpdatePreview();
            FirstLineIndentCombo.LostFocus += (_, _) => UpdatePreview();

            // Update preview on key press (for editable combos)
            FontFamilyCombo.PreviewKeyDown += (_, _) => Dispatcher.BeginInvoke(new Action(UpdatePreview));
            FontSizeCombo.PreviewKeyDown += (_, _) => Dispatcher.BeginInvoke(new Action(UpdatePreview));
            IndentCombo.PreviewKeyDown += (_, _) => Dispatcher.BeginInvoke(new Action(UpdatePreview));
            FirstLineIndentCombo.PreviewKeyDown += (_, _) => Dispatcher.BeginInvoke(new Action(UpdatePreview));
        }

        /// <summary>
        /// Switches the UI to show settings for the given style.
        /// </summary>
        private void SwitchToStyle(string style)
        {
            // Save current UI values to _currentSettings before switching
            SaveUIToSettings(_activeStyle);

            _activeStyle = style;
            LoadStyleToUI(style);
        }

        /// <summary>
        /// Loads the specified style's settings from _currentSettings into the UI controls.
        /// </summary>
        private void LoadStyleToUI(string style)
        {
            switch (style)
            {
                case "Heading":
                    FontFamilyCombo.Text = _currentSettings.HeadingFontFamily;
                    FontSizeCombo.Text = _currentSettings.HeadingFontSize.ToString();
                    IndentCombo.Text = _currentSettings.HeadingIndent.ToString();
                    FirstLineIndentCombo.Text = _currentSettings.HeadingFirstLineIndent.ToString();
                    AlignmentCombo.SelectedIndex = _currentSettings.GetAlignment(_currentSettings.HeadingAlignment) switch
                    {
                        TextAlignment.Left => 0,
                        TextAlignment.Center => 1,
                        TextAlignment.Right => 2,
                        TextAlignment.Justify => 3,
                        _ => 0
                    };
                    SetLineSpacing(_currentSettings.HeadingLineSpacing);
                    FontWeightCombo.SelectedIndex = _currentSettings.HeadingFontWeight == "Bold" ? 0 : 1;
                    FontStyleCombo.SelectedIndex = 1; // Normal
                    FontWeightPanel.Visibility = Visibility.Visible;
                    FontStylePanel.Visibility = Visibility.Collapsed;
                    break;

                case "Epigraph":
                    FontFamilyCombo.Text = _currentSettings.EpigraphFontFamily;
                    FontSizeCombo.Text = _currentSettings.EpigraphFontSize.ToString();
                    IndentCombo.Text = _currentSettings.EpigraphIndent.ToString();
                    FirstLineIndentCombo.Text = _currentSettings.EpigraphFirstLineIndent.ToString();
                    AlignmentCombo.SelectedIndex = _currentSettings.GetAlignment(_currentSettings.EpigraphAlignment) switch
                    {
                        TextAlignment.Left => 0,
                        TextAlignment.Center => 1,
                        TextAlignment.Right => 2,
                        TextAlignment.Justify => 3,
                        _ => 0
                    };
                    SetLineSpacing(_currentSettings.EpigraphLineSpacing);
                    FontWeightCombo.SelectedIndex = 1; // Normal
                    FontStyleCombo.SelectedIndex = _currentSettings.EpigraphFontStyle == "Italic" ? 0 : 1;
                    FontWeightPanel.Visibility = Visibility.Collapsed;
                    FontStylePanel.Visibility = Visibility.Visible;
                    break;

                default: // Normal
                    FontFamilyCombo.Text = _currentSettings.FontFamily;
                    FontSizeCombo.Text = _currentSettings.FontSize.ToString();
                    IndentCombo.Text = _currentSettings.Indent.ToString();
                    FirstLineIndentCombo.Text = _currentSettings.FirstLineIndent.ToString();
                    AlignmentCombo.SelectedIndex = _currentSettings.GetAlignment() switch
                    {
                        TextAlignment.Left => 0,
                        TextAlignment.Center => 1,
                        TextAlignment.Right => 2,
                        TextAlignment.Justify => 3,
                        _ => 0
                    };
                    SetLineSpacing(_currentSettings.LineSpacing);
                    FontWeightCombo.SelectedIndex = 1; // Normal
                    FontStyleCombo.SelectedIndex = 1; // Normal
                    FontWeightPanel.Visibility = Visibility.Collapsed;
                    FontStylePanel.Visibility = Visibility.Collapsed;
                    break;
            }

            UpdatePreview();
        }

        /// <summary>
        /// Saves the current UI values back to _currentSettings for the given style.
        /// </summary>
        private void SaveUIToSettings(string style)
        {
            string fontName = GetComboText(FontFamilyCombo);
            double.TryParse(GetComboText(FontSizeCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double fontSize);
            double.TryParse(GetComboText(IndentCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double indent);
            double.TryParse(GetComboText(FirstLineIndentCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double firstLineIndent);

            var alignment = AlignmentCombo.SelectedIndex switch
            {
                1 => "Center",
                2 => "Right",
                3 => "Justify",
                _ => "Left"
            };

            double lineSpacing = 1.5;
            if (LineSpacingCombo.SelectedItem is ComboBoxItem lsItem &&
                lsItem.Content is string lsText &&
                double.TryParse(lsText, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedLs))
            {
                lineSpacing = parsedLs;
            }

            string fontWeight = FontWeightCombo.SelectedIndex == 0 ? "Bold" : "Normal";
            string fontStyle = FontStyleCombo.SelectedIndex == 0 ? "Italic" : "Normal";

            switch (style)
            {
                case "Heading":
                    _currentSettings.HeadingFontFamily = string.IsNullOrEmpty(fontName) ? _currentSettings.HeadingFontFamily : fontName;
                    _currentSettings.HeadingFontSize = fontSize > 0 ? fontSize : _currentSettings.HeadingFontSize;
                    _currentSettings.HeadingIndent = indent;
                    _currentSettings.HeadingFirstLineIndent = firstLineIndent;
                    _currentSettings.HeadingAlignment = alignment;
                    _currentSettings.HeadingLineSpacing = lineSpacing;
                    _currentSettings.HeadingFontWeight = fontWeight;
                    break;

                case "Epigraph":
                    _currentSettings.EpigraphFontFamily = string.IsNullOrEmpty(fontName) ? _currentSettings.EpigraphFontFamily : fontName;
                    _currentSettings.EpigraphFontSize = fontSize > 0 ? fontSize : _currentSettings.EpigraphFontSize;
                    _currentSettings.EpigraphIndent = indent;
                    _currentSettings.EpigraphFirstLineIndent = firstLineIndent;
                    _currentSettings.EpigraphAlignment = alignment;
                    _currentSettings.EpigraphLineSpacing = lineSpacing;
                    _currentSettings.EpigraphFontStyle = fontStyle;
                    break;

                default: // Normal
                    _currentSettings.FontFamily = string.IsNullOrEmpty(fontName) ? _currentSettings.FontFamily : fontName;
                    _currentSettings.FontSize = fontSize > 0 ? fontSize : _currentSettings.FontSize;
                    _currentSettings.Indent = indent;
                    _currentSettings.FirstLineIndent = firstLineIndent;
                    _currentSettings.Alignment = alignment;
                    _currentSettings.LineSpacing = lineSpacing;
                    break;
            }
        }

        /// <summary>
        /// Sets the line spacing combo to the closest matching value.
        /// </summary>
        private void SetLineSpacing(double value)
        {
            for (int i = 0; i < LineSpacingCombo.Items.Count; i++)
            {
                if (LineSpacingCombo.Items[i] is ComboBoxItem item &&
                    item.Content is string text &&
                    double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double itemValue) &&
                    System.Math.Abs(itemValue - value) < 0.01)
                {
                    LineSpacingCombo.SelectedIndex = i;
                    return;
                }
            }
            // Default to 1.5 if no match
            LineSpacingCombo.SelectedIndex = 2;
        }

        private void UpdatePreview()
        {
            try
            {
                // Font family
                string fontName = GetComboText(FontFamilyCombo);
                if (!string.IsNullOrEmpty(fontName))
                {
                    PreviewText.FontFamily = new FontFamily(fontName);
                }

                // Font size
                if (double.TryParse(GetComboText(FontSizeCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double size) && size > 0)
                {
                    PreviewText.FontSize = size;
                }

                // Indent (left margin)
                if (double.TryParse(GetComboText(IndentCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double indent))
                {
                    PreviewText.Margin = new Thickness(indent, 0, 0, 0);
                }

                // First-line indent
                if (double.TryParse(GetComboText(FirstLineIndentCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double firstLineIndent))
                {
                    PreviewText.Padding = new Thickness(firstLineIndent, 0, 0, 0);
                }

                // Alignment
                PreviewText.TextAlignment = AlignmentCombo.SelectedIndex switch
                {
                    1 => TextAlignment.Center,
                    2 => TextAlignment.Right,
                    3 => TextAlignment.Justify,
                    _ => TextAlignment.Left
                };

                // Line spacing (approximate with LineHeight)
                if (LineSpacingCombo.SelectedItem is ComboBoxItem lsItem &&
                    lsItem.Content is string lsText &&
                    double.TryParse(lsText, NumberStyles.Any, CultureInfo.InvariantCulture, out double lineSpacing) &&
                    double.TryParse(GetComboText(FontSizeCombo), NumberStyles.Any, CultureInfo.InvariantCulture, out double fontSize) && fontSize > 0)
                {
                    PreviewText.LineHeight = fontSize * lineSpacing;
                    PreviewText.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                }

                // Font weight
                PreviewText.FontWeight = FontWeightCombo.SelectedIndex == 0 ? FontWeights.Bold : FontWeights.Normal;

                // Font style
                PreviewText.FontStyle = FontStyleCombo.SelectedIndex == 0 ? FontStyles.Italic : FontStyles.Normal;
            }
            catch
            {
                // Ignore preview errors
            }
        }

        /// <summary>
        /// Gets the text from a ComboBox, whether it's a selected item or typed text.
        /// </summary>
        private static string GetComboText(ComboBox combo)
        {
            if (combo.SelectedItem is ComboBoxItem item)
                return item.Content?.ToString() ?? string.Empty;
            return combo.Text;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Save current UI to settings before collecting results
            SaveUIToSettings(_activeStyle);

            // Validate and collect values for the Normal style (used as default in the editor)
            string fontName = _currentSettings.FontFamily;
            if (string.IsNullOrEmpty(fontName))
            {
                MessageBox.Show("Укажите название шрифта для основного стиля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NormalStyleRadio.IsChecked = true;
                FontFamilyCombo.Focus();
                return;
            }

            if (_currentSettings.FontSize <= 0)
            {
                MessageBox.Show("Укажите корректный размер шрифта для основного стиля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NormalStyleRadio.IsChecked = true;
                FontSizeCombo.Focus();
                return;
            }

            // Return the Normal style values for backward compatibility
            SelectedFontFamily = _currentSettings.FontFamily;
            SelectedFontSize = _currentSettings.FontSize;
            SelectedIndent = _currentSettings.Indent;
            SelectedFirstLineIndent = _currentSettings.FirstLineIndent;
            SelectedAlignment = _currentSettings.GetAlignment();
            SelectedLineSpacing = _currentSettings.LineSpacing;

            DialogResult = true;
            Close();
        }

        private void SaveDefaultButton_Click(object sender, RoutedEventArgs e)
        {
            // Save current UI to settings
            SaveUIToSettings(_activeStyle);

            // Validate Normal style
            if (string.IsNullOrEmpty(_currentSettings.FontFamily))
            {
                MessageBox.Show("Укажите название шрифта для основного стиля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentSettings.FontSize <= 0)
            {
                MessageBox.Show("Укажите корректный размер шрифта для основного стиля.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            StyleSettings.SaveToFile(_currentSettings);

            MessageBox.Show("Настройки всех стилей сохранены по умолчанию.", "Сохранено",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }

}