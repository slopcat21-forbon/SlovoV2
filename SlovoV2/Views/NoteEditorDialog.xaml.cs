using System.Windows;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for NoteEditorDialog.xaml
    /// </summary>
    public partial class NoteEditorDialog : Window
    {
        public NoteEditorDialog(NoteViewModel noteViewModel)
        {
            InitializeComponent();
            WindowStateService.Restore(this);
            DataContext = noteViewModel;
            Title = noteViewModel.Title;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);
            WindowStateService.Save(this);
        }
    }
}