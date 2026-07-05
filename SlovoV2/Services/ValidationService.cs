using System.IO;
using SlovoV2.Models;

namespace SlovoV2.Services
{
    /// <summary>
    /// Provides validation services for projects, chapters, and metadata.
    /// </summary>
    public class ValidationService
    {
        /// <summary>
        /// Validates a complete project and returns a list of validation errors.
        /// </summary>
        public List<string> ValidateProject(Project project)
        {
            var errors = new List<string>();

            if (project == null)
            {
                errors.Add("Project cannot be null.");
                return errors;
            }

            errors.AddRange(ValidateMeta(project.Meta));

            if (project.Chapters == null)
            {
                errors.Add("Chapters list cannot be null.");
            }
            else
            {
                for (int i = 0; i < project.Chapters.Count; i++)
                {
                    var chapterErrors = ValidateChapter(project.Chapters[i]);
                    errors.AddRange(chapterErrors.Select(e => $"Chapter {i + 1}: {e}"));
                }
            }

            if (project.Characters == null)
            {
                errors.Add("Characters list cannot be null.");
            }
            else
            {
                for (int i = 0; i < project.Characters.Count; i++)
                {
                    var characterErrors = ValidateCharacter(project.Characters[i]);
                    errors.AddRange(characterErrors.Select(e => $"Character {i + 1}: {e}"));
                }
            }

            if (project.Notes == null)
            {
                errors.Add("Notes list cannot be null.");
            }
            else
            {
                for (int i = 0; i < project.Notes.Count; i++)
                {
                    var noteErrors = ValidateNote(project.Notes[i]);
                    errors.AddRange(noteErrors.Select(e => $"Note {i + 1}: {e}"));
                }
            }

            return errors;
        }

        /// <summary>
        /// Validates project metadata.
        /// </summary>
        public List<string> ValidateMeta(ProjectMeta meta)
        {
            var errors = new List<string>();

            if (meta == null)
            {
                errors.Add("Project metadata cannot be null.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(meta.Name))
                errors.Add("Project name is required.");

            if (meta.Name.Length > 200)
                errors.Add("Project name cannot exceed 200 characters.");

            if (meta.Author?.Length > 100)
                errors.Add("Author name cannot exceed 100 characters.");

            if (meta.Description?.Length > 2000)
                errors.Add("Description cannot exceed 2000 characters.");

            if (meta.CreatedAt == default)
                errors.Add("Creation date is not set.");

            if (meta.ModifiedAt == default)
                errors.Add("Modification date is not set.");

            return errors;
        }

        /// <summary>
        /// Validates a single chapter.
        /// </summary>
        public List<string> ValidateChapter(Chapter chapter)
        {
            var errors = new List<string>();

            if (chapter == null)
            {
                errors.Add("Chapter cannot be null.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(chapter.Title))
                errors.Add("Chapter title is required.");

            if (chapter.Title.Length > 300)
                errors.Add("Chapter title cannot exceed 300 characters.");

            if (chapter.Content?.Length > 10_000_000)
                errors.Add("Chapter content exceeds maximum length (10,000,000 characters).");

            if (!Enum.IsDefined(typeof(ChapterStatus), chapter.Status))
                errors.Add($"Invalid chapter status: {chapter.Status}");

            return errors;
        }

        /// <summary>
        /// Validates a single character.
        /// </summary>
        public List<string> ValidateCharacter(Character character)
        {
            var errors = new List<string>();

            if (character == null)
            {
                errors.Add("Character cannot be null.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(character.Name))
                errors.Add("Character name is required.");

            if (character.Name.Length > 200)
                errors.Add("Character name cannot exceed 200 characters.");

            if (character.Description?.Length > 2000)
                errors.Add("Character description cannot exceed 2000 characters.");

            if (character.Notes?.Length > 10_000)
                errors.Add("Character notes exceed maximum length (10,000 characters).");

            return errors;
        }

        /// <summary>
        /// Validates a single note.
        /// </summary>
        public List<string> ValidateNote(Note note)
        {
            var errors = new List<string>();

            if (note == null)
            {
                errors.Add("Note cannot be null.");
                return errors;
            }

            if (string.IsNullOrWhiteSpace(note.Title))
                errors.Add("Note title is required.");

            if (note.Title.Length > 300)
                errors.Add("Note title cannot exceed 300 characters.");

            if (note.Content?.Length > 10_000_000)
                errors.Add("Note content exceeds maximum length (10,000,000 characters).");

            return errors;
        }

        /// <summary>
        /// Validates a file path for project operations.
        /// </summary>
        public List<string> ValidateFilePath(string filePath)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(filePath))
                errors.Add("File path cannot be empty.");

            if (filePath?.Length > 260)
                errors.Add("File path is too long.");

            var invalidChars = Path.GetInvalidPathChars();
            if (filePath?.Any(c => invalidChars.Contains(c)) == true)
                errors.Add("File path contains invalid characters.");

            return errors;
        }

        /// <summary>
        /// Checks if a project is valid (no errors).
        /// </summary>
        public bool IsProjectValid(Project project)
        {
            return ValidateProject(project).Count == 0;
        }
    }
}