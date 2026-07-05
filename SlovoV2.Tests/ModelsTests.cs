using SlovoV2.Models;
using Xunit;

namespace SlovoV2.Tests
{
    /// <summary>
    /// Unit tests for the data models.
    /// </summary>
    public class ModelsTests
    {
        [Fact]
        public void ProjectMeta_DefaultValues_AreSet()
        {
            var meta = new ProjectMeta();

            Assert.NotEqual(Guid.Empty, meta.Id);
            Assert.Equal("1.0.0", meta.Version);
            Assert.Equal("ru-RU", meta.Language);
            Assert.NotEqual(default, meta.CreatedAt);
            Assert.NotEqual(default, meta.ModifiedAt);
        }

        [Fact]
        public void ProjectMeta_ToString_ReturnsFormattedString()
        {
            var meta = new ProjectMeta
            {
                Name = "Test Project",
                Author = "Test Author",
                Version = "2.0.0"
            };

            var result = meta.ToString();
            Assert.Contains("Test Project", result);
            Assert.Contains("Test Author", result);
            Assert.Contains("2.0.0", result);
        }

        [Fact]
        public void Chapter_DefaultValues_AreSet()
        {
            var chapter = new Chapter();

            Assert.NotEqual(Guid.Empty, chapter.Id);
            Assert.Equal(ChapterStatus.Draft, chapter.Status);
            Assert.NotEqual(default, chapter.CreatedAt);
            Assert.NotEqual(default, chapter.ModifiedAt);
            Assert.Equal(0, chapter.WordCount);
            Assert.Equal(0, chapter.CharacterCount);
        }

        [Fact]
        public void Chapter_WordCount_CalculatesCorrectly()
        {
            var chapter = new Chapter
            {
                Content = "one two three four five six seven"
            };

            Assert.Equal(7, chapter.WordCount);
        }

        [Fact]
        public void Chapter_WordCount_EmptyContent_ReturnsZero()
        {
            var chapter = new Chapter();
            Assert.Equal(0, chapter.WordCount);

            chapter.Content = "";
            Assert.Equal(0, chapter.WordCount);

            chapter.Content = "   ";
            Assert.Equal(0, chapter.WordCount);
        }

        [Fact]
        public void Chapter_CharacterCount_CalculatesCorrectly()
        {
            var chapter = new Chapter
            {
                Content = "Hello"
            };

            Assert.Equal(5, chapter.CharacterCount);
        }

        [Fact]
        public void Chapter_CharacterCountWithoutSpaces_ExcludesWhitespace()
        {
            var chapter = new Chapter
            {
                Content = "H e l l o"
            };

            Assert.Equal(5, chapter.CharacterCountWithoutSpaces);
        }

        [Fact]
        public void Chapter_CharacterCountWithoutSpaces_EmptyContent_ReturnsZero()
        {
            var chapter = new Chapter();
            Assert.Equal(0, chapter.CharacterCountWithoutSpaces);
        }

        [Fact]
        public void Chapter_AuthorSheets_CalculatesCorrectly()
        {
            // 1 author's sheet = 40,000 characters without spaces
            var chapter = new Chapter
            {
                Content = new string('A', 80_000)
            };

            Assert.Equal(2.0, chapter.AuthorSheets, 2);
        }

        [Fact]
        public void Chapter_AuthorSheets_ZeroContent_ReturnsZero()
        {
            var chapter = new Chapter();
            Assert.Equal(0, chapter.AuthorSheets);
        }

        [Fact]
        public void Chapter_AuthorSheets_PartialSheet_CalculatesCorrectly()
        {
            var chapter = new Chapter
            {
                Content = new string('A', 20_000)
            };

            Assert.Equal(0.5, chapter.AuthorSheets, 2);
        }

        [Fact]
        public void Chapter_ToString_ReturnsFormattedString()
        {
            var chapter = new Chapter
            {
                Title = "Introduction",
                OrderIndex = 0,
                Status = ChapterStatus.InProgress,
                Content = "Some content here"
            };

            var result = chapter.ToString();
            Assert.Contains("Introduction", result);
            Assert.Contains("InProgress", result);
            Assert.Contains("3", result); // word count
        }

        [Fact]
        public void Project_DefaultValues_AreSet()
        {
            var project = new Project();

            Assert.NotNull(project.Meta);
            Assert.NotNull(project.Chapters);
            Assert.Empty(project.Chapters);
            Assert.Equal(0, project.ChapterCount);
        }

        [Fact]
        public void Project_AddChapter_AddsToList()
        {
            var project = new Project();
            var chapter = new Chapter { Title = "Chapter 1" };

            project.AddChapter(chapter);

            Assert.Single(project.Chapters);
            Assert.Equal(0, chapter.OrderIndex);
        }

        [Fact]
        public void Project_AddChapter_AtSpecificIndex()
        {
            var project = new Project();
            var chapter1 = new Chapter { Title = "Chapter 1" };
            var chapter2 = new Chapter { Title = "Chapter 2" };
            var chapter3 = new Chapter { Title = "Chapter 3" };

            project.AddChapter(chapter1);
            project.AddChapter(chapter3);
            project.AddChapter(chapter2, index: 1);

            Assert.Equal(3, project.ChapterCount);
            Assert.Equal("Chapter 1", project.Chapters[0].Title);
            Assert.Equal("Chapter 2", project.Chapters[1].Title);
            Assert.Equal("Chapter 3", project.Chapters[2].Title);
        }

        [Fact]
        public void Project_RemoveChapter_RemovesCorrectly()
        {
            var project = new Project();
            var chapter = new Chapter { Title = "Chapter 1" };
            project.AddChapter(chapter);

            var result = project.RemoveChapter(chapter.Id);

            Assert.True(result);
            Assert.Empty(project.Chapters);
        }

        [Fact]
        public void Project_RemoveChapter_NonExistent_ReturnsFalse()
        {
            var project = new Project();
            var result = project.RemoveChapter(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void Project_MoveChapter_MovesCorrectly()
        {
            var project = new Project();
            var ch1 = new Chapter { Title = "A" };
            var ch2 = new Chapter { Title = "B" };
            var ch3 = new Chapter { Title = "C" };

            project.AddChapter(ch1);
            project.AddChapter(ch2);
            project.AddChapter(ch3);

            project.MoveChapter(0, 2);

            Assert.Equal("B", project.Chapters[0].Title);
            Assert.Equal("C", project.Chapters[1].Title);
            Assert.Equal("A", project.Chapters[2].Title);
        }

        [Fact]
        public void Project_MoveChapter_InvalidIndex_ThrowsException()
        {
            var project = new Project();
            project.AddChapter(new Chapter { Title = "A" });

            Assert.Throws<ArgumentOutOfRangeException>(() => project.MoveChapter(0, 5));
            Assert.Throws<ArgumentOutOfRangeException>(() => project.MoveChapter(-1, 0));
        }

        [Fact]
        public void Project_UpdateStatistics_CalculatesCorrectly()
        {
            var project = new Project();
            project.AddChapter(new Chapter { Content = "one two three" });
            project.AddChapter(new Chapter { Content = "four five six" });

            project.UpdateStatistics();

            Assert.Equal(6, project.Meta.TotalWordCount);
            Assert.Equal(26, project.Meta.TotalCharacterCount); // "one two three" = 13 chars, "four five six" = 13 chars, total = 26
        }

        [Fact]
        public void Project_AddChapter_Null_ThrowsException()
        {
            var project = new Project();
            Assert.Throws<ArgumentNullException>(() => project.AddChapter(null!));
        }

        [Fact]
        public void Project_DefaultValues_CharactersAndNotesAreEmpty()
        {
            var project = new Project();

            Assert.NotNull(project.Characters);
            Assert.Empty(project.Characters);
            Assert.NotNull(project.Notes);
            Assert.Empty(project.Notes);
            Assert.Equal(0, project.CharacterCount);
            Assert.Equal(0, project.NoteCount);
        }

        [Fact]
        public void Project_AddCharacter_AddsToList()
        {
            var project = new Project();
            var character = new Character { Name = "Hero" };

            project.AddCharacter(character);

            Assert.Single(project.Characters);
            Assert.Equal(0, character.OrderIndex);
        }

        [Fact]
        public void Project_RemoveCharacter_RemovesCorrectly()
        {
            var project = new Project();
            var character = new Character { Name = "Hero" };
            project.AddCharacter(character);

            var result = project.RemoveCharacter(character.Id);

            Assert.True(result);
            Assert.Empty(project.Characters);
        }

        [Fact]
        public void Project_RemoveCharacter_NonExistent_ReturnsFalse()
        {
            var project = new Project();
            var result = project.RemoveCharacter(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void Project_AddCharacter_Null_ThrowsException()
        {
            var project = new Project();
            Assert.Throws<ArgumentNullException>(() => project.AddCharacter(null!));
        }

        [Fact]
        public void Project_AddNote_AddsToList()
        {
            var project = new Project();
            var note = new Note { Title = "My Note" };

            project.AddNote(note);

            Assert.Single(project.Notes);
            Assert.Equal(0, note.OrderIndex);
        }

        [Fact]
        public void Project_RemoveNote_RemovesCorrectly()
        {
            var project = new Project();
            var note = new Note { Title = "My Note" };
            project.AddNote(note);

            var result = project.RemoveNote(note.Id);

            Assert.True(result);
            Assert.Empty(project.Notes);
        }

        [Fact]
        public void Project_RemoveNote_NonExistent_ReturnsFalse()
        {
            var project = new Project();
            var result = project.RemoveNote(Guid.NewGuid());

            Assert.False(result);
        }

        [Fact]
        public void Project_AddNote_Null_ThrowsException()
        {
            var project = new Project();
            Assert.Throws<ArgumentNullException>(() => project.AddNote(null!));
        }

        [Fact]
        public void Character_DefaultValues_AreSet()
        {
            var character = new Character();

            Assert.NotEqual(Guid.Empty, character.Id);
            Assert.NotEqual(default, character.CreatedAt);
            Assert.NotEqual(default, character.ModifiedAt);
            Assert.Equal(string.Empty, character.Name);
            Assert.Equal(string.Empty, character.Description);
            Assert.Equal(string.Empty, character.Notes);
        }

        [Fact]
        public void Character_ToString_ReturnsFormattedString()
        {
            var character = new Character
            {
                Name = "Hero",
                OrderIndex = 0
            };

            var result = character.ToString();
            Assert.Contains("Hero", result);
        }

        [Fact]
        public void Note_DefaultValues_AreSet()
        {
            var note = new Note();

            Assert.NotEqual(Guid.Empty, note.Id);
            Assert.NotEqual(default, note.CreatedAt);
            Assert.NotEqual(default, note.ModifiedAt);
            Assert.Equal(string.Empty, note.Title);
            Assert.Equal(string.Empty, note.Content);
        }

        [Fact]
        public void Note_ToString_ReturnsFormattedString()
        {
            var note = new Note
            {
                Title = "Important Note",
                OrderIndex = 0
            };

            var result = note.ToString();
            Assert.Contains("Important Note", result);
        }
    }
}