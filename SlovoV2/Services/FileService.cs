using System.IO;
using System.Text.Json;
using SlovoV2.Models;

namespace SlovoV2.Services
{
    /// <summary>
    /// Provides file operations for saving and loading projects in JSON format.
    /// </summary>
    public class FileService
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        /// <summary>
        /// Saves a project to the specified file path in JSON format.
        /// </summary>
        /// <param name="project">The project to save.</param>
        /// <param name="filePath">The full file path where the project will be saved.</param>
        /// <exception cref="ArgumentNullException">Thrown when project is null.</exception>
        /// <exception cref="ArgumentException">Thrown when filePath is null or empty.</exception>
        /// <exception cref="IOException">Thrown when an I/O error occurs.</exception>
        public async Task SaveProjectAsync(Project project, string filePath)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            project.UpdateStatistics();

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(project, JsonOptions);
            await File.WriteAllTextAsync(filePath, json);
        }

        /// <summary>
        /// Loads a project from the specified file path.
        /// </summary>
        /// <param name="filePath">The full file path to load the project from.</param>
        /// <returns>The loaded project.</returns>
        /// <exception cref="FileNotFoundException">Thrown when the file does not exist.</exception>
        /// <exception cref="JsonException">Thrown when the JSON is invalid.</exception>
        public async Task<Project> LoadProjectAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Project file not found.", filePath);

            var json = await File.ReadAllTextAsync(filePath);
            var project = JsonSerializer.Deserialize<Project>(json, JsonOptions);

            if (project == null)
                throw new InvalidOperationException("Failed to deserialize project from file.");

            project.UpdateStatistics();
            return project;
        }

        /// <summary>
        /// Checks if a file exists at the specified path.
        /// </summary>
        public bool FileExists(string filePath)
        {
            return !string.IsNullOrWhiteSpace(filePath) && File.Exists(filePath);
        }

        /// <summary>
        /// Gets the file extension for SlovoV2 project files.
        /// </summary>
        public static string ProjectFileExtension => ".slovoproj";

        /// <summary>
        /// Gets the filter string for open/save file dialogs.
        /// </summary>
        public static string FileDialogFilter => "SlovoV2 Project Files (*.slovoproj)|*.slovoproj|JSON Files (*.json)|*.json|All Files (*.*)|*.*";
    }
}