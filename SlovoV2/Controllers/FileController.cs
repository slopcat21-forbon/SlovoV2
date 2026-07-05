using SlovoV2.Models;
using SlovoV2.Services;

namespace SlovoV2.Controllers
{
    /// <summary>
    /// Controller for managing file operations (save/load projects).
    /// </summary>
    public class FileController
    {
        private readonly FileService _fileService;
        private readonly ValidationService _validationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileController"/> class.
        /// </summary>
        public FileController()
        {
            _fileService = new FileService();
            _validationService = new ValidationService();
        }

        /// <summary>
        /// Saves a project to the specified file path.
        /// </summary>
        /// <param name="project">The project to save.</param>
        /// <param name="filePath">The file path to save to.</param>
        /// <exception cref="ArgumentNullException">Thrown when project is null.</exception>
        /// <exception cref="ArgumentException">Thrown when filePath is invalid.</exception>
        public async Task SaveProjectAsync(Project project, string filePath)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            var pathErrors = _validationService.ValidateFilePath(filePath);
            if (pathErrors.Count > 0)
                throw new ArgumentException($"Invalid file path: {string.Join("; ", pathErrors)}");

            var projectErrors = _validationService.ValidateProject(project);
            if (projectErrors.Count > 0)
                throw new InvalidOperationException($"Cannot save project with validation errors: {string.Join("; ", projectErrors)}");

            await _fileService.SaveProjectAsync(project, filePath);
        }

        /// <summary>
        /// Loads a project from the specified file path.
        /// </summary>
        /// <param name="filePath">The file path to load from.</param>
        /// <returns>The loaded project.</returns>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the loaded project has validation errors.</exception>
        public async Task<Project> LoadProjectAsync(string filePath)
        {
            var pathErrors = _validationService.ValidateFilePath(filePath);
            if (pathErrors.Count > 0)
                throw new ArgumentException($"Invalid file path: {string.Join("; ", pathErrors)}");

            var project = await _fileService.LoadProjectAsync(filePath);

            var projectErrors = _validationService.ValidateProject(project);
            if (projectErrors.Count > 0)
                throw new InvalidOperationException($"Loaded project has validation errors: {string.Join("; ", projectErrors)}");

            return project;
        }

        /// <summary>
        /// Checks if a project file exists at the specified path.
        /// </summary>
        public bool FileExists(string filePath)
        {
            return _fileService.FileExists(filePath);
        }

        /// <summary>
        /// Gets the file extension for SlovoV2 project files.
        /// </summary>
        public static string ProjectFileExtension => FileService.ProjectFileExtension;

        /// <summary>
        /// Gets the filter string for open/save file dialogs.
        /// </summary>
        public static string FileDialogFilter => FileService.FileDialogFilter;
    }
}