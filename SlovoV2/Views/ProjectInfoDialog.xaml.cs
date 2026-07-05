using System.Windows;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for ProjectInfoDialog.xaml
    /// </summary>
    public partial class ProjectInfoDialog : Window
    {
        public ProjectInfoDialog(MainViewModel mainViewModel)
        {
            InitializeComponent();
            WindowStateService.Restore(this);
            DataContext = mainViewModel;
            Title = mainViewModel.Localization["ProjectInfo"];
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }
}