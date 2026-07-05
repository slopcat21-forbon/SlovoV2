using System.Windows.Input;

namespace SlovoV2.ViewModels
{
    /// <summary>
    /// ViewModel for the new project dialog.
    /// </summary>
    public class NewProjectViewModel : BaseViewModel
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
                OnPropertyChanged(nameof(CanCreate));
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
        /// Gets whether the project can be created (name is required).
        /// </summary>
        public bool CanCreate => !string.IsNullOrWhiteSpace(ProjectName);

        /// <summary>
        /// Command to confirm creation.
        /// </summary>
        public ICommand CreateCommand { get; }
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Occurs when the dialog should close.
        /// </summary>
        public event EventHandler<bool>? CloseRequested;

        public NewProjectViewModel()
        {
            CreateCommand = new RelayCommand(_ => RequestClose(true), _ => CanCreate);
            CancelCommand = new RelayCommand(_ => RequestClose(false));
        }

        private void RequestClose(bool result)
        {
            CloseRequested?.Invoke(this, result);
        }
    }
}