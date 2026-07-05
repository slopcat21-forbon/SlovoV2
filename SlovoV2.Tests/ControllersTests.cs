using SlovoV2.Controllers;
using SlovoV2.Models;
using Xunit;

namespace SlovoV2.Tests
{
    /// <summary>
    /// Unit tests for the controllers layer.
    /// </summary>
    public class ControllersTests
    {
        #region MainController Tests

        [Fact]
        public void MainController_CreateProject_CreatesSuccessfully()
        {
            var controller = new MainController();
            var project = controller.CreateProject("Test", "Author", "Desc");

            Assert.NotNull(project);
            Assert.Equal("Test", project.Meta.Name);
            Assert.True(controller.HasProject());
        }

        [Fact]
        public void MainController_GetCurrentProject_ReturnsProject()
        {
            var controller = new MainController();
            controller.CreateProject("Test", "Author", "Desc");

            var project = controller.GetCurrentProject();

            Assert.NotNull(project);
            Assert.Equal("Test", project!.Meta.Name);
        }

        [Fact]
        public void MainController_GetCurrentProject_NoProject_ReturnsNull()
        {
            var controller = new MainController();
            Assert.Null(controller.GetCurrentProject());
        }

        [Fact]
        public void MainController_HasProject_ReturnsCorrectState()
        {
            var controller = new MainController();
            Assert.False(controller.HasProject());

            controller.CreateProject("Test", "Author", "Desc");
            Assert.True(controller.HasProject());
        }

        [Fact]
        public void MainController_GetCurrentFilePath_NoProject_ReturnsNull()
        {
            var controller = new MainController();
            Assert.Null(controller.GetCurrentFilePath());
        }

        [Fact]
        public void MainController_ProjectManager_IsAvailable()
        {
            var controller = new MainController();
            Assert.NotNull(controller.ProjectManager);
        }

        [Fact]
        public void MainController_FileService_IsAvailable()
        {
            var controller = new MainController();
            Assert.NotNull(controller.FileService);
        }

        [Fact]
        public void MainController_ValidationService_IsAvailable()
        {
            var controller = new MainController();
            Assert.NotNull(controller.ValidationService);
        }

        #endregion

        #region ChapterController Tests

        [Fact]
        public void ChapterController_Constructor_NullManager_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => new ChapterController(null!));
        }

        [Fact]
        public void ChapterController_AddChapter_AddsToProject()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);

            var chapter = chapterController.AddChapter("New Chapter");

            Assert.NotNull(chapter);
            Assert.Equal("New Chapter", chapter.Title);
            Assert.Single(chapterController.GetChapters());
        }

        [Fact]
        public void ChapterController_RemoveChapter_RemovesSuccessfully()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);
            var chapter = chapterController.AddChapter("Chapter 1");

            var result = chapterController.RemoveChapter(chapter.Id);

            Assert.True(result);
            Assert.Empty(chapterController.GetChapters());
        }

        [Fact]
        public void ChapterController_MoveChapter_MovesCorrectly()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);
            chapterController.AddChapter("A");
            chapterController.AddChapter("B");
            chapterController.AddChapter("C");

            chapterController.MoveChapter(0, 2);

            var chapters = chapterController.GetChapters();
            Assert.Equal("B", chapters[0].Title);
            Assert.Equal("C", chapters[1].Title);
            Assert.Equal("A", chapters[2].Title);
        }

        [Fact]
        public void ChapterController_UpdateContent_UpdatesCorrectly()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);
            var chapter = chapterController.AddChapter("Chapter 1");

            chapterController.UpdateContent(chapter.Id, "Updated content");

            var loaded = chapterController.GetChapter(chapter.Id);
            Assert.NotNull(loaded);
            Assert.Equal("Updated content", loaded!.Content);
        }

        [Fact]
        public void ChapterController_UpdateTitle_UpdatesCorrectly()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);
            var chapter = chapterController.AddChapter("Old Title");

            chapterController.UpdateTitle(chapter.Id, "New Title");

            var loaded = chapterController.GetChapter(chapter.Id);
            Assert.NotNull(loaded);
            Assert.Equal("New Title", loaded!.Title);
        }

        [Fact]
        public void ChapterController_UpdateStatus_UpdatesCorrectly()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);
            var chapter = chapterController.AddChapter("Chapter 1");

            chapterController.UpdateStatus(chapter.Id, ChapterStatus.Completed);

            var loaded = chapterController.GetChapter(chapter.Id);
            Assert.NotNull(loaded);
            Assert.Equal(ChapterStatus.Completed, loaded!.Status);
        }

        [Fact]
        public void ChapterController_GetChapter_NonExistent_ReturnsNull()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);

            var chapter = chapterController.GetChapter(Guid.NewGuid());

            Assert.Null(chapter);
        }

        [Fact]
        public void ChapterController_ValidateChapter_ValidatesCorrectly()
        {
            var mainController = new MainController();
            mainController.CreateProject("Test", "Author", "Desc");
            var chapterController = new ChapterController(mainController.ProjectManager);

            var validChapter = new Chapter { Title = "Valid" };
            var invalidChapter = new Chapter { Title = "" };

            Assert.Empty(chapterController.ValidateChapter(validChapter));
            Assert.NotEmpty(chapterController.ValidateChapter(invalidChapter));
        }

        #endregion

        #region FileController Tests

        [Fact]
        public void FileController_ProjectFileExtension_IsCorrect()
        {
            Assert.Equal(".slovoproj", FileController.ProjectFileExtension);
        }

        [Fact]
        public void FileController_FileDialogFilter_ContainsExtension()
        {
            Assert.Contains(".slovoproj", FileController.FileDialogFilter);
        }

        [Fact]
        public void FileController_FileExists_ReturnsCorrectResult()
        {
            var controller = new FileController();
            var tempFile = Path.GetTempFileName();

            try
            {
                Assert.True(controller.FileExists(tempFile));
                Assert.False(controller.FileExists(@"C:\nonexistent\file.slovoproj"));
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public async Task FileController_SaveAndLoadProject_RoundTrip()
        {
            var controller = new FileController();
            var project = new Project
            {
                Meta = new ProjectMeta
                {
                    Name = "FileController Test",
                    Author = "Tester"
                }
            };
            project.AddChapter(new Chapter { Title = "Ch1", Content = "Hello World" });

            var tempFile = Path.GetTempFileName() + ".slovoproj";

            try
            {
                await controller.SaveProjectAsync(project, tempFile);
                var loaded = await controller.LoadProjectAsync(tempFile);

                Assert.NotNull(loaded);
                Assert.Equal("FileController Test", loaded.Meta.Name);
                Assert.Single(loaded.Chapters);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public async Task FileController_SaveProject_NullProject_ThrowsException()
        {
            var controller = new FileController();
            await Assert.ThrowsAsync<ArgumentNullException>(() => controller.SaveProjectAsync(null!, "path"));
        }

        [Fact]
        public async Task FileController_SaveProject_InvalidPath_ThrowsException()
        {
            var controller = new FileController();
            var project = new Project { Meta = new ProjectMeta { Name = "Test" } };

            await Assert.ThrowsAsync<ArgumentException>(() => controller.SaveProjectAsync(project, ""));
        }

        [Fact]
        public async Task FileController_LoadProject_NonExistentFile_ThrowsException()
        {
            var controller = new FileController();
            await Assert.ThrowsAsync<FileNotFoundException>(() => controller.LoadProjectAsync(@"C:\nonexistent\file.slovoproj"));
        }

        #endregion
    }
}