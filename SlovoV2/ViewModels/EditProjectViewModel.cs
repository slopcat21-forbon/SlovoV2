using System.Windows.Input;

namespace SlovoV2.ViewModels
{
    /// <summary>
    /// ViewModel for the edit project dialog.
    /// </summary>
    public class EditProjectViewModel : BaseViewModel
    {
        private string _projectName = string.Empty;
        private string _author = string.Empty;
        private string _description = string.Empty;

        /// <summary>
        /// Gets or sets the project name.
        /// </summary>
        public string ProjectName
        {
            get => _projectName;
            set
            {
                SetProperty(ref _projectName, value);
                OnPropertyChanged(nameof(CanSave));
            }
        }

        /// <summary>
        /// Gets or sets the author name.
        /// </summary>
        public string Author
        {
            get => _author;
            set => SetProperty(ref _author, value);
        }

        /// <summary>
        /// Gets or sets the project description.
        /// </summary>
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        /// <summary>
        /// Gets whether the project can be saved (name is required).
        /// </summary>
        public bool CanSave => !string.IsNullOrWhiteSpace(ProjectName);

        /// <summary>
        /// Command to confirm saving.
        /// </summary>
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Occurs when the dialog should close.
        /// </summary>
        public event EventHandler<bool>? CloseRequested;

        public EditProjectViewModel(string projectName, string author, string description)
        {
            _projectName = projectName;
            _author = author;
            _description = description;

            SaveCommand = new RelayCommand(_ => RequestClose(true), _ => CanSave);
            CancelCommand = new RelayCommand(_ => RequestClose(false));
        }

        private void RequestClose(bool result)
        {
            CloseRequested?.Invoke(this, result);
        }
    }
}