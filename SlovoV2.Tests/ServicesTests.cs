using SlovoV2.Models;
using SlovoV2.Services;
using Xunit;

namespace SlovoV2.Tests
{
    /// <summary>
    /// Unit tests for the services layer.
    /// </summary>
    public class ServicesTests
    {
        #region ValidationService Tests

        [Fact]
        public void ValidationService_ValidateProject_ValidProject_ReturnsNoErrors()
        {
            var service = new ValidationService();
            var project = new Project
            {
                Meta = new ProjectMeta
                {
                    Name = "Test Project",
                    Author = "Author",
                    Description = "Description"
                }
            };

            var errors = service.ValidateProject(project);

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidationService_ValidateProject_NullProject_ReturnsError()
        {
            var service = new ValidationService();
            var errors = service.ValidateProject(null!);

            Assert.Single(errors);
            Assert.Contains("null", errors[0]);
        }

        [Fact]
        public void ValidationService_ValidateProject_EmptyName_ReturnsError()
        {
            var service = new ValidationService();
            var project = new Project
            {
                Meta = new ProjectMeta { Name = "" }
            };

            var errors = service.ValidateProject(project);

            Assert.Contains(errors, e => e.Contains("name") && e.Contains("required"));
        }

        [Fact]
        public void ValidationService_ValidateProject_NameTooLong_ReturnsError()
        {
            var service = new ValidationService();
            var project = new Project
            {
                Meta = new ProjectMeta { Name = new string('A', 201) }
            };

            var errors = service.ValidateProject(project);

            Assert.Contains(errors, e => e.Contains("200"));
        }

        [Fact]
        public void ValidationService_ValidateChapter_NullChapter_ReturnsError()
        {
            var service = new ValidationService();
            var errors = service.ValidateChapter(null!);

            Assert.Single(errors);
        }

        [Fact]
        public void ValidationService_ValidateChapter_EmptyTitle_ReturnsError()
        {
            var service = new ValidationService();
            var chapter = new Chapter { Title = "" };

            var errors = service.ValidateChapter(chapter);

            Assert.Contains(errors, e => e.Contains("title"));
        }

        [Fact]
        public void ValidationService_ValidateChapter_ValidChapter_ReturnsNoErrors()
        {
            var service = new ValidationService();
            var chapter = new Chapter
            {
                Title = "Valid Chapter",
                Content = "Some content"
            };

            var errors = service.ValidateChapter(chapter);

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidationService_ValidateChapter_InvalidStatus_ReturnsError()
        {
            var service = new ValidationService();
            var chapter = new Chapter
            {
                Title = "Test",
                Status = (ChapterStatus)999
            };

            var errors = service.ValidateChapter(chapter);

            Assert.Contains(errors, e => e.Contains("status"));
        }

        [Fact]
        public void ValidationService_ValidateFilePath_EmptyPath_ReturnsError()
        {
            var service = new ValidationService();
            var errors = service.ValidateFilePath("");

            Assert.NotEmpty(errors);
        }

        [Fact]
        public void ValidationService_ValidateFilePath_ValidPath_ReturnsNoErrors()
        {
            var service = new ValidationService();
            var errors = service.ValidateFilePath(@"C:\valid\path\project.slovoproj");

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidationService_IsProjectValid_ValidProject_ReturnsTrue()
        {
            var service = new ValidationService();
            var project = new Project
            {
                Meta = new ProjectMeta { Name = "Valid" }
            };

            Assert.True(service.IsProjectValid(project));
        }

        [Fact]
        public void ValidationService_IsProjectValid_InvalidProject_ReturnsFalse()
        {
            var service = new ValidationService();
            var project = new Project
            {
                Meta = new ProjectMeta { Name = "" }
            };

            Assert.False(service.IsProjectValid(project));
        }

        [Fact]
        public void ValidationService_ValidateCharacter_NullCharacter_ReturnsError()
        {
            var service = new ValidationService();
            var errors = service.ValidateCharacter(null!);

            Assert.Single(errors);
        }

        [Fact]
        public void ValidationService_ValidateCharacter_EmptyName_ReturnsError()
        {
            var service = new ValidationService();
            var character = new Character { Name = "" };

            var errors = service.ValidateCharacter(character);

            Assert.Contains(errors, e => e.Contains("name"));
        }

        [Fact]
        public void ValidationService_ValidateCharacter_ValidCharacter_ReturnsNoErrors()
        {
            var service = new ValidationService();
            var character = new Character
            {
                Name = "Hero",
                Description = "A brave hero"
            };

            var errors = service.ValidateCharacter(character);

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidationService_ValidateNote_NullNote_ReturnsError()
        {
            var service = new ValidationService();
            var errors = service.ValidateNote(null!);

            Assert.Single(errors);
        }

        [Fact]
        public void ValidationService_ValidateNote_EmptyTitle_ReturnsError()
        {
            var service = new ValidationService();
            var note = new Note { Title = "" };

            var errors = service.ValidateNote(note);

            Assert.Contains(errors, e => e.Contains("title"));
        }

        [Fact]
        public void ValidationService_ValidateNote_ValidNote_ReturnsNoErrors()
        {
            var service = new ValidationService();
            var note = new Note
            {
                Title = "My Note",
                Content = "Some content"
            };

            var errors = service.ValidateNote(note);

            Assert.Empty(errors);
        }

        #endregion

        #region ProjectManager Tests

        [Fact]
        public void ProjectManager_CreateProject_CreatesSuccessfully()
        {
            var manager = new ProjectManager();
            var project = manager.CreateProject("Test", "Author", "Desc");

            Assert.NotNull(project);
            Assert.Equal("Test", project.Meta.Name);
            Assert.Equal("Author", project.Meta.Author);
            Assert.True(manager.HasProject);
        }

        [Fact]
        public void ProjectManager_CreateProject_EmptyName_ThrowsException()
        {
            var manager = new ProjectManager();

            Assert.Throws<InvalidOperationException>(() => manager.CreateProject("", "Author", "Desc"));
        }

        [Fact]
        public void ProjectManager_AddChapter_AddsToProject()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var chapter = manager.AddChapter("Chapter 1");

            Assert.NotNull(chapter);
            Assert.Equal("Chapter 1", chapter.Title);
            Assert.Single(manager.CurrentProject!.Chapters);
        }

        [Fact]
        public void ProjectManager_AddChapter_NoProject_ThrowsException()
        {
            var manager = new ProjectManager();

            Assert.Throws<InvalidOperationException>(() => manager.AddChapter("Chapter 1"));
        }

        [Fact]
        public void ProjectManager_RemoveChapter_RemovesSuccessfully()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var chapter = manager.AddChapter("Chapter 1");

            var result = manager.RemoveChapter(chapter.Id);

            Assert.True(result);
            Assert.Empty(manager.CurrentProject!.Chapters);
        }

        [Fact]
        public void ProjectManager_RemoveChapter_NonExistent_ReturnsFalse()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var result = manager.RemoveChapter(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void ProjectManager_MoveChapter_MovesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            manager.AddChapter("A");
            manager.AddChapter("B");
            manager.AddChapter("C");

            manager.MoveChapter(0, 2);

            Assert.Equal("B", manager.CurrentProject!.Chapters[0].Title);
            Assert.Equal("C", manager.CurrentProject.Chapters[1].Title);
            Assert.Equal("A", manager.CurrentProject.Chapters[2].Title);
        }

        [Fact]
        public void ProjectManager_UpdateChapterContent_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var chapter = manager.AddChapter("Chapter 1");

            manager.UpdateChapterContent(chapter.Id, "New content here");

            Assert.Equal("New content here", manager.CurrentProject!.Chapters[0].Content);
        }

        [Fact]
        public void ProjectManager_UpdateChapterTitle_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var chapter = manager.AddChapter("Old Title");

            manager.UpdateChapterTitle(chapter.Id, "New Title");

            Assert.Equal("New Title", manager.CurrentProject!.Chapters[0].Title);
        }

        [Fact]
        public void ProjectManager_UpdateChapterStatus_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var chapter = manager.AddChapter("Chapter 1");

            manager.UpdateChapterStatus(chapter.Id, ChapterStatus.Completed);

            Assert.Equal(ChapterStatus.Completed, manager.CurrentProject!.Chapters[0].Status);
        }

        [Fact]
        public void ProjectManager_NewProject_ClearsCurrentProject()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            Assert.True(manager.HasProject);

            manager.NewProject();

            Assert.False(manager.HasProject);
            Assert.Null(manager.CurrentProject);
        }

        [Fact]
        public void ProjectManager_GetValidationErrors_NoProject_ReturnsError()
        {
            var manager = new ProjectManager();
            var errors = manager.GetValidationErrors();

            Assert.Contains(errors, e => e.Contains("No project"));
        }

        [Fact]
        public void ProjectManager_GetValidationErrors_ValidProject_ReturnsNoErrors()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var errors = manager.GetValidationErrors();

            Assert.Empty(errors);
        }

        [Fact]
        public void ProjectManager_UpdateStatistics_IncludesNewMetrics()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            manager.AddChapter("Ch1", "Hello World");
            manager.AddChapter("Ch2", "NoSpaces");

            var meta = manager.CurrentProject!.Meta;

            Assert.Equal(3, meta.TotalWordCount); // "Hello World" = 2, "NoSpaces" = 1
            Assert.Equal(19, meta.TotalCharacterCount); // "Hello World" (11) + "NoSpaces" (8) = 19
            Assert.Equal(18, meta.TotalCharacterCountWithoutSpaces); // "HelloWorld" (10) + "NoSpaces" (8) = 18
            Assert.Equal(0.0, meta.TotalAuthorSheets, 2); // 18 / 40000 = 0.00045, rounds to 0.0
        }

        [Fact]
        public void ProjectManager_ProjectChanged_EventFires()
        {
            var manager = new ProjectManager();
            bool eventFired = false;
            manager.ProjectChanged += (s, e) => eventFired = true;

            manager.CreateProject("Test", "Author", "Desc");

            Assert.True(eventFired);
        }

        [Fact]
        public void ProjectManager_ChapterChanged_EventFires()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            bool eventFired = false;
            manager.ChapterChanged += (s, e) => eventFired = true;

            manager.AddChapter("New Chapter");

            Assert.True(eventFired);
        }

        [Fact]
        public void ProjectManager_AddCharacter_AddsToProject()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var character = manager.AddCharacter("Hero");

            Assert.NotNull(character);
            Assert.Equal("Hero", character.Name);
            Assert.Single(manager.CurrentProject!.Characters);
        }

        [Fact]
        public void ProjectManager_AddCharacter_NoProject_ThrowsException()
        {
            var manager = new ProjectManager();

            Assert.Throws<InvalidOperationException>(() => manager.AddCharacter("Hero"));
        }

        [Fact]
        public void ProjectManager_RemoveCharacter_RemovesSuccessfully()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var character = manager.AddCharacter("Hero");

            var result = manager.RemoveCharacter(character.Id);

            Assert.True(result);
            Assert.Empty(manager.CurrentProject!.Characters);
        }

        [Fact]
        public void ProjectManager_RemoveCharacter_NonExistent_ReturnsFalse()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var result = manager.RemoveCharacter(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void ProjectManager_UpdateCharacterName_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var character = manager.AddCharacter("Old Name");

            manager.UpdateCharacterName(character.Id, "New Name");

            Assert.Equal("New Name", manager.CurrentProject!.Characters[0].Name);
        }

        [Fact]
        public void ProjectManager_UpdateCharacterDescription_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var character = manager.AddCharacter("Hero");

            manager.UpdateCharacterDescription(character.Id, "A brave hero");

            Assert.Equal("A brave hero", manager.CurrentProject!.Characters[0].Description);
        }

        [Fact]
        public void ProjectManager_UpdateCharacterNotes_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var character = manager.AddCharacter("Hero");

            manager.UpdateCharacterNotes(character.Id, "Some notes");

            Assert.Equal("Some notes", manager.CurrentProject!.Characters[0].Notes);
        }

        [Fact]
        public void ProjectManager_AddNote_AddsToProject()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var note = manager.AddNote("My Note");

            Assert.NotNull(note);
            Assert.Equal("My Note", note.Title);
            Assert.Single(manager.CurrentProject!.Notes);
        }

        [Fact]
        public void ProjectManager_AddNote_NoProject_ThrowsException()
        {
            var manager = new ProjectManager();

            Assert.Throws<InvalidOperationException>(() => manager.AddNote("My Note"));
        }

        [Fact]
        public void ProjectManager_RemoveNote_RemovesSuccessfully()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var note = manager.AddNote("My Note");

            var result = manager.RemoveNote(note.Id);

            Assert.True(result);
            Assert.Empty(manager.CurrentProject!.Notes);
        }

        [Fact]
        public void ProjectManager_RemoveNote_NonExistent_ReturnsFalse()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");

            var result = manager.RemoveNote(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void ProjectManager_UpdateNoteTitle_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var note = manager.AddNote("Old Title");

            manager.UpdateNoteTitle(note.Id, "New Title");

            Assert.Equal("New Title", manager.CurrentProject!.Notes[0].Title);
        }

        [Fact]
        public void ProjectManager_UpdateNoteContent_UpdatesCorrectly()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            var note = manager.AddNote("My Note");

            manager.UpdateNoteContent(note.Id, "Updated content");

            Assert.Equal("Updated content", manager.CurrentProject!.Notes[0].Content);
        }

        [Fact]
        public void ProjectManager_CharacterChanged_EventFires()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            bool eventFired = false;
            manager.CharacterChanged += (s, e) => eventFired = true;

            manager.AddCharacter("Hero");

            Assert.True(eventFired);
        }

        [Fact]
        public void ProjectManager_NoteChanged_EventFires()
        {
            var manager = new ProjectManager();
            manager.CreateProject("Test", "Author", "Desc");
            bool eventFired = false;
            manager.NoteChanged += (s, e) => eventFired = true;

            manager.AddNote("My Note");

            Assert.True(eventFired);
        }

        #endregion

        #region FileService Tests

        [Fact]
        public async Task FileService_SaveAndLoadProject_RoundTrip()
        {
            var service = new FileService();
            var project = new Project
            {
                Meta = new ProjectMeta
                {
                    Name = "Round Trip Test",
                    Author = "Tester"
                }
            };
            project.AddChapter(new Chapter { Title = "Ch1", Content = "Content" });

            var tempFile = Path.GetTempFileName() + ".slovoproj";

            try
            {
                await service.SaveProjectAsync(project, tempFile);
                Assert.True(File.Exists(tempFile));

                var loaded = await service.LoadProjectAsync(tempFile);

                Assert.NotNull(loaded);
                Assert.Equal("Round Trip Test", loaded.Meta.Name);
                Assert.Single(loaded.Chapters);
                Assert.Equal("Ch1", loaded.Chapters[0].Title);
                Assert.Equal("Content", loaded.Chapters[0].Content);
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public async Task FileService_SaveProject_NullProject_ThrowsException()
        {
            var service = new FileService();
            await Assert.ThrowsAsync<ArgumentNullException>(() => service.SaveProjectAsync(null!, "path"));
        }

        [Fact]
        public async Task FileService_SaveProject_EmptyPath_ThrowsException()
        {
            var service = new FileService();
            var project = new Project { Meta = new ProjectMeta { Name = "Test" } };

            await Assert.ThrowsAsync<ArgumentException>(() => service.SaveProjectAsync(project, ""));
        }

        [Fact]
        public async Task FileService_LoadProject_NonExistentFile_ThrowsException()
        {
            var service = new FileService();
            await Assert.ThrowsAsync<FileNotFoundException>(() => service.LoadProjectAsync(@"C:\nonexistent\file.slovoproj"));
        }

        [Fact]
        public void FileService_FileExists_ReturnsCorrectResult()
        {
            var service = new FileService();
            var tempFile = Path.GetTempFileName();

            try
            {
                Assert.True(service.FileExists(tempFile));
                Assert.False(service.FileExists(@"C:\nonexistent\file.slovoproj"));
            }
            finally
            {
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }

        [Fact]
        public void FileService_ProjectFileExtension_IsCorrect()
        {
            Assert.Equal(".slovoproj", FileService.ProjectFileExtension);
        }

        [Fact]
        public void FileService_FileDialogFilter_ContainsExtension()
        {
            Assert.Contains(".slovoproj", FileService.FileDialogFilter);
        }

        #endregion

        #region LocalizationService Tests

        [Fact]
        public void LocalizationService_DefaultCulture_IsRussian()
        {
            var service = new LocalizationService();
            Assert.Equal("ru-RU", service.CurrentCulture);
        }

        [Fact]
        public void LocalizationService_GetString_ReturnsRussianByDefault()
        {
            var service = new LocalizationService();
            var title = service["AppTitle"];

            Assert.Contains("Менеджер проектов", title);
        }

        [Fact]
        public void LocalizationService_SwitchToEnglish_ReturnsEnglishStrings()
        {
            var service = new LocalizationService();
            service.CurrentCulture = "en-US";

            var title = service["AppTitle"];

            Assert.Contains("Project Manager", title);
        }

        [Fact]
        public void LocalizationService_GetString_UnknownKey_ReturnsKeyInBrackets()
        {
            var service = new LocalizationService();
            var result = service["NonExistentKey"];

            Assert.Equal("[NonExistentKey]", result);
        }

        [Fact]
        public void LocalizationService_CultureChanged_EventFires()
        {
            var service = new LocalizationService();
            bool eventFired = false;
            service.CultureChanged += (s, e) => eventFired = true;

            service.CurrentCulture = "en-US";

            Assert.True(eventFired);
        }

        [Fact]
        public void LocalizationService_SupportedCultures_ContainsRussianAndEnglish()
        {
            var cultures = LocalizationService.SupportedCultures;

            Assert.Contains("ru-RU", cultures);
            Assert.Contains("en-US", cultures);
        }

        [Fact]
        public void LocalizationService_GetCultureDisplayName_ReturnsCorrectNames()
        {
            Assert.Equal("Русский", LocalizationService.GetCultureDisplayName("ru-RU"));
            Assert.Equal("English", LocalizationService.GetCultureDisplayName("en-US"));
        }

        #endregion
    }
}