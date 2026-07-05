using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using SlovoV2.Services;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for DocumentSettingsDialog.xaml
    /// Allows the user to configure PagePadding (margins) for the editor document.
    /// </summary>
    public partial class DocumentSettingsDialog : Window
    {
        /// <summary>
        /// Gets the selected PagePadding as a Thickness.
        /// </summary>
        public Thickness SelectedPagePadding { get; private set; }

        private readonly StyleSettings _currentSettings;

        public DocumentSettingsDialog(Thickness currentPadding)
        {
            InitializeComponent();
            WindowStateService.Restore(this);

            _currentSettings = StyleSettings.LoadFromFile();

            // Load current values
            LeftPaddingCombo.Text = currentPadding.Left.ToString(CultureInfo.InvariantCulture);
            RightPaddingCombo.Text = currentPadding.Right.ToString(CultureInfo.InvariantCulture);
            TopPaddingCombo.Text = currentPadding.Top.ToString(CultureInfo.InvariantCulture);
            BottomPaddingCombo.Text = currentPadding.Bottom.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Gets a numeric value from an editable ComboBox.
        /// </summary>
        private static double GetPaddingValue(ComboBox combo)
        {
            string text;
            if (combo.SelectedItem is ComboBoxItem item)
                text = item.Content?.ToString() ?? combo.Text;
            else
                text = combo.Text;

            double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value);
            return value;
        }

        /// <summary>
        /// Collects the padding values from the UI.
        /// </summary>
        private Thickness CollectPadding()
        {
            return new Thickness(
                GetPaddingValue(LeftPaddingCombo),
                GetPaddingValue(TopPaddingCombo),
                GetPaddingValue(RightPaddingCombo),
                GetPaddingValue(BottomPaddingCombo));
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedPagePadding = CollectPadding();
            DialogResult = true;
            Close();
        }

        private void SaveDefaultButton_Click(object sender, RoutedEventArgs e)
        {
            var padding = CollectPadding();
            _currentSettings.SetPagePadding(padding);
            StyleSettings.SaveToFile(_currentSettings);

            SelectedPagePadding = padding;
            DialogResult = true;
            Close();

            MessageBox.Show("Настройки отступов сохранены по умолчанию.", "Сохранено",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }
}