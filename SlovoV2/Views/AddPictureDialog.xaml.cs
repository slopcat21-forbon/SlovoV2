using System.Windows;
using SlovoV2.Services;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for AddPictureDialog.xaml
    /// </summary>
    public partial class AddPictureDialog : Window
    {
        public string PictureName => NameTextBox.Text.Trim();
        public string PictureDescription => DescriptionTextBox.Text.Trim();

        public AddPictureDialog()
        {
            InitializeComponent();
            WindowStateService.Restore(this);
            NameTextBox.Focus();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название картинки.", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NameTextBox.Focus();
                return;
            }

            DialogResult = true;
            Close();
        }
    }
}