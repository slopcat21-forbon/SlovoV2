using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => WindowStateService.Restore(this);
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        WindowStateService.Save(this);
    }

    private void ChapterList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm && vm.OpenChapterCommand.CanExecute(null))
        {
            vm.OpenChapterCommand.Execute(null);
        }
    }

    private void CharacterList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm && vm.OpenCharacterCommand.CanExecute(null))
        {
            vm.OpenCharacterCommand.Execute(null);
        }
    }

    private void NoteList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm && vm.OpenNoteCommand.CanExecute(null))
        {
            vm.OpenNoteCommand.Execute(null);
        }
    }

    private void PictureList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (DataContext is MainViewModel vm && vm.OpenPictureCommand.CanExecute(null))
        {
            vm.OpenPictureCommand.Execute(null);
        }
    }
}