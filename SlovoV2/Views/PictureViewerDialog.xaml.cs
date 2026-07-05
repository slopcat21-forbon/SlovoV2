using System.Windows;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for PictureViewerDialog.xaml
    /// </summary>
    public partial class PictureViewerDialog : Window
    {
        public PictureViewerDialog(PictureViewModel pictureViewModel)
        {
            InitializeComponent();
            WindowStateService.Restore(this);
            DataContext = pictureViewModel;
            Title = pictureViewModel.Name;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }
}