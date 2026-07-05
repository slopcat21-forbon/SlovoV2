using System.Text.Json.Serialization;

namespace SlovoV2.Models
{
    /// <summary>
    /// Represents a complete project containing metadata, chapters, characters, and notes.
    /// </summary>
    public class Project
    {
        /// <summary>
        /// Gets or sets the project metadata.
        /// </summary>
        [JsonPropertyName("meta")]
        public ProjectMeta Meta { get; set; } = new ProjectMeta();

        /// <summary>
        /// Gets or sets the list of chapters in the project.
        /// </summary>
        [JsonPropertyName("chapters")]
        public List<Chapter> Chapters { get; set; } = new List<Chapter>();

        /// <summary>
        /// Gets or sets the list of characters in the project.
        /// </summary>
        [JsonPropertyName("characters")]
        public List<Character> Characters { get; set; } = new List<Character>();

        /// <summary>
        /// Gets or sets the list of notes in the project.
        /// </summary>
        [JsonPropertyName("notes")]
        public List<Note> Notes { get; set; } = new List<Note>();

        /// <summary>
        /// Gets or sets the list of pictures in the project.
        /// </summary>
        [JsonPropertyName("pictures")]
        public List<Picture> Pictures { get; set; } = new List<Picture>();

        /// <summary>
        /// Gets the total number of chapters.
        /// </summary>
        [JsonIgnore]
        public int ChapterCount => Chapters?.Count ?? 0;

        /// <summary>
        /// Gets the total number of characters.
        /// </summary>
        [JsonIgnore]
        public int CharacterCount => Characters?.Count ?? 0;

        /// <summary>
        /// Gets the total number of notes.
        /// </summary>
        [JsonIgnore]
        public int NoteCount => Notes?.Count ?? 0;

        /// <summary>
        /// Gets the total number of pictures.
        /// </summary>
        [JsonIgnore]
        public int PictureCount => Pictures?.Count ?? 0;

        /// <summary>
        /// Calculates and updates aggregate statistics (word count, character count, author sheets) from all chapters.
        /// </summary>
        public void UpdateStatistics()
        {
            if (Meta == null) return;

            Meta.TotalWordCount = Chapters?.Sum(c => c.WordCount) ?? 0;
            Meta.TotalCharacterCount = Chapters?.Sum(c => c.CharacterCount) ?? 0;
            Meta.TotalCharacterCountWithoutSpaces = Chapters?.Sum(c => c.CharacterCountWithoutSpaces) ?? 0;
            Meta.TotalAuthorSheets = Meta.TotalCharacterCountWithoutSpaces > 0
                ? Math.Round(Meta.TotalCharacterCountWithoutSpaces / 40_000.0, 2)
                : 0;
            Meta.ModifiedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Adds a chapter to the project at the specified index, or at the end if not specified.
        /// </summary>
        public void AddChapter(Chapter chapter, int? index = null)
        {
            if (chapter == null)
                throw new ArgumentNullException(nameof(chapter));

            if (index.HasValue)
                Chapters.Insert(index.Value, chapter);
            else
                Chapters.Add(chapter);

            ReorderChapters();
            UpdateStatistics();
        }

        /// <summary>
        /// Removes a chapter by its ID.
        /// </summary>
        public bool RemoveChapter(Guid chapterId)
        {
            var chapter = Chapters.FirstOrDefault(c => c.Id == chapterId);
            if (chapter == null) return false;

            Chapters.Remove(chapter);
            ReorderChapters();
            UpdateStatistics();
            return true;
        }

        /// <summary>
        /// Moves a chapter from one index to another.
        /// </summary>
        public void MoveChapter(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || fromIndex >= Chapters.Count)
                throw new ArgumentOutOfRangeException(nameof(fromIndex));
            if (toIndex < 0 || toIndex >= Chapters.Count)
                throw new ArgumentOutOfRangeException(nameof(toIndex));

            var chapter = Chapters[fromIndex];
            Chapters.RemoveAt(fromIndex);
            Chapters.Insert(toIndex, chapter);
            ReorderChapters();
            UpdateStatistics();
        }

        /// <summary>
        /// Adds a character to the project at the specified index, or at the end if not specified.
        /// </summary>
        public void AddCharacter(Character character, int? index = null)
        {
            if (character == null)
                throw new ArgumentNullException(nameof(character));

            if (index.HasValue)
                Characters.Insert(index.Value, character);
            else
                Characters.Add(character);

            ReorderCharacters();
        }

        /// <summary>
        /// Removes a character by its ID.
        /// </summary>
        public bool RemoveCharacter(Guid characterId)
        {
            var character = Characters.FirstOrDefault(c => c.Id == characterId);
            if (character == null) return false;

            Characters.Remove(character);
            ReorderCharacters();
            return true;
        }

        /// <summary>
        /// Adds a note to the project at the specified index, or at the end if not specified.
        /// </summary>
        public void AddNote(Note note, int? index = null)
        {
            if (note == null)
                throw new ArgumentNullException(nameof(note));

            if (index.HasValue)
                Notes.Insert(index.Value, note);
            else
                Notes.Add(note);

            ReorderNotes();
        }

        /// <summary>
        /// Removes a note by its ID.
        /// </summary>
        public bool RemoveNote(Guid noteId)
        {
            var note = Notes.FirstOrDefault(n => n.Id == noteId);
            if (note == null) return false;

            Notes.Remove(note);
            ReorderNotes();
            return true;
        }

        /// <summary>
        /// Recalculates the OrderIndex for all chapters based on their position in the list.
        /// </summary>
        private void ReorderChapters()
        {
            for (int i = 0; i < Chapters.Count; i++)
            {
                Chapters[i].OrderIndex = i;
            }
        }

        /// <summary>
        /// Recalculates the OrderIndex for all characters based on their position in the list.
        /// </summary>
        private void ReorderCharacters()
        {
            for (int i = 0; i < Characters.Count; i++)
            {
                Characters[i].OrderIndex = i;
            }
        }

        /// <summary>
        /// Recalculates the OrderIndex for all notes based on their position in the list.
        /// </summary>
        private void ReorderNotes()
        {
            for (int i = 0; i < Notes.Count; i++)
            {
                Notes[i].OrderIndex = i;
            }
        }

        /// <summary>
        /// Adds a picture to the project at the specified index, or at the end if not specified.
        /// </summary>
        public void AddPicture(Picture picture, int? index = null)
        {
            if (picture == null)
                throw new ArgumentNullException(nameof(picture));

            if (index.HasValue)
                Pictures.Insert(index.Value, picture);
            else
                Pictures.Add(picture);

            ReorderPictures();
        }

        /// <summary>
        /// Removes a picture by its ID.
        /// </summary>
        public bool RemovePicture(Guid pictureId)
        {
            var picture = Pictures.FirstOrDefault(p => p.Id == pictureId);
            if (picture == null) return false;

            Pictures.Remove(picture);
            ReorderPictures();
            return true;
        }

        /// <summary>
        /// Recalculates the OrderIndex for all pictures based on their position in the list.
        /// </summary>
        private void ReorderPictures()
        {
            for (int i = 0; i < Pictures.Count; i++)
            {
                Pictures[i].OrderIndex = i;
            }
        }
    }
}