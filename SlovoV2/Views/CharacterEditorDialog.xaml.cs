using System.Windows;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for CharacterEditorDialog.xaml
    /// </summary>
    public partial class CharacterEditorDialog : Window
    {
        public CharacterEditorDialog(CharacterViewModel characterViewModel)
        {
            InitializeComponent();
            WindowStateService.Restore(this);
            DataContext = characterViewModel;
            Title = characterViewModel.Name;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }
}