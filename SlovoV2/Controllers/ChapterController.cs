using SlovoV2.Models;
using SlovoV2.Services;

namespace SlovoV2.Controllers
{
    /// <summary>
    /// Controller for managing chapter operations.
    /// </summary>
    public class ChapterController
    {
        private readonly ProjectManager _projectManager;
        private readonly ValidationService _validationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChapterController"/> class.
        /// </summary>
        public ChapterController(ProjectManager projectManager)
        {
            _projectManager = projectManager ?? throw new ArgumentNullException(nameof(projectManager));
            _validationService = new ValidationService();
        }

        /// <summary>
        /// Adds a new chapter to the current project.
        /// </summary>
        public Chapter AddChapter(string title, string? content = null)
        {
            return _projectManager.AddChapter(title, content);
        }

        /// <summary>
        /// Removes a chapter by its ID.
        /// </summary>
        public bool RemoveChapter(Guid chapterId)
        {
            return _projectManager.RemoveChapter(chapterId);
        }

        /// <summary>
        /// Moves a chapter from one index to another.
        /// </summary>
        public void MoveChapter(int fromIndex, int toIndex)
        {
            _projectManager.MoveChapter(fromIndex, toIndex);
        }

        /// <summary>
        /// Updates the content of a chapter.
        /// </summary>
        public void UpdateContent(Guid chapterId, string content)
        {
            _projectManager.UpdateChapterContent(chapterId, content);
        }

        /// <summary>
        /// Updates the title of a chapter.
        /// </summary>
        public void UpdateTitle(Guid chapterId, string title)
        {
            _projectManager.UpdateChapterTitle(chapterId, title);
        }

        /// <summary>
        /// Updates the status of a chapter.
        /// </summary>
        public void UpdateStatus(Guid chapterId, ChapterStatus status)
        {
            _projectManager.UpdateChapterStatus(chapterId, status);
        }

        /// <summary>
        /// Gets all chapters from the current project.
        /// </summary>
        public List<Chapter> GetChapters()
        {
            return _projectManager.CurrentProject?.Chapters ?? new List<Chapter>();
        }

        /// <summary>
        /// Gets a chapter by its ID.
        /// </summary>
        public Chapter? GetChapter(Guid chapterId)
        {
            return _projectManager.CurrentProject?.Chapters.FirstOrDefault(c => c.Id == chapterId);
        }

        /// <summary>
        /// Validates a chapter and returns error messages.
        /// </summary>
        public List<string> ValidateChapter(Chapter chapter)
        {
            return _validationService.ValidateChapter(chapter);
        }
    }
}