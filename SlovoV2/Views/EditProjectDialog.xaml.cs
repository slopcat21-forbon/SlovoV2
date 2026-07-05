using System.Windows;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for EditProjectDialog.xaml
    /// </summary>
    public partial class EditProjectDialog : Window
    {
        public EditProjectDialog(string projectName, string author, string description)
        {
            InitializeComponent();
            WindowStateService.Restore(this);

            var vm = new EditProjectViewModel(projectName, author, description);
            vm.CloseRequested += (_, result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = vm;
        }

        public string ProjectName => ((EditProjectViewModel)DataContext).ProjectName;
        public string Author => ((EditProjectViewModel)DataContext).Author;
        public string Description => ((EditProjectViewModel)DataContext).Description;

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }
}