using SlovoV2.Models;
using SlovoV2.Services;

namespace SlovoV2.Controllers
{
    /// <summary>
    /// Main controller that coordinates between services and the UI.
    /// Provides a simplified API for the ViewModel layer.
    /// </summary>
    public class MainController
    {
        private readonly ProjectManager _projectManager;
        private readonly FileService _fileService;
        private readonly ValidationService _validationService;

        /// <summary>
        /// Gets the project manager instance.
        /// </summary>
        public ProjectManager ProjectManager => _projectManager;

        /// <summary>
        /// Gets the file service instance.
        /// </summary>
        public FileService FileService => _fileService;

        /// <summary>
        /// Gets the validation service instance.
        /// </summary>
        public ValidationService ValidationService => _validationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainController"/> class.
        /// </summary>
        public MainController()
        {
            _projectManager = new ProjectManager();
            _fileService = new FileService();
            _validationService = new ValidationService();
        }

        /// <summary>
        /// Creates a new project with the specified parameters.
        /// </summary>
        public Project CreateProject(string name, string author, string description, string language = "ru-RU")
        {
            return _projectManager.CreateProject(name, author, description, language);
        }

        /// <summary>
        /// Saves the current project to the specified path.
        /// </summary>
        public async Task SaveProjectAsync(string? filePath = null)
        {
            await _projectManager.SaveProjectAsync(filePath);
        }

        /// <summary>
        /// Loads a project from the specified file path.
        /// </summary>
        public async Task<Project> LoadProjectAsync(string filePath)
        {
            await _projectManager.LoadProjectAsync(filePath);
            return _projectManager.CurrentProject!;
        }

        /// <summary>
        /// Gets the current project.
        /// </summary>
        public Project? GetCurrentProject() => _projectManager.CurrentProject;

        /// <summary>
        /// Gets the current file path.
        /// </summary>
        public string? GetCurrentFilePath() => _projectManager.CurrentFilePath;

        /// <summary>
        /// Checks if a project is loaded.
        /// </summary>
        public bool HasProject() => _projectManager.HasProject;
    }
}