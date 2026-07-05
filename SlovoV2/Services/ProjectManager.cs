using SlovoV2.Models;

namespace SlovoV2.Services
{
    /// <summary>
    /// Manages project operations including creation, chapter management, character management, note management, and statistics.
    /// </summary>
    public class ProjectManager
    {
        private readonly ValidationService _validationService;
        private readonly FileService _fileService;

        /// <summary>
        /// Gets the currently loaded project.
        /// </summary>
        public Project? CurrentProject { get; private set; }

        /// <summary>
        /// Gets the file path of the currently loaded project, if any.
        /// </summary>
        public string? CurrentFilePath { get; private set; }

        /// <summary>
        /// Occurs when the current project changes.
        /// </summary>
        public event EventHandler? ProjectChanged;

        /// <summary>
        /// Occurs when a chapter is added, removed, or modified.
        /// </summary>
        public event EventHandler<ChapterEventArgs>? ChapterChanged;

        /// <summary>
        /// Occurs when a character is added, removed, or modified.
        /// </summary>
        public event EventHandler<CharacterEventArgs>? CharacterChanged;

        /// <summary>
        /// Occurs when a note is added, removed, or modified.
        /// </summary>
        public event EventHandler<NoteEventArgs>? NoteChanged;

        /// <summary>
        /// Occurs when a picture is added, removed, or modified.
        /// </summary>
        public event EventHandler<PictureEventArgs>? PictureChanged;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectManager"/> class.
        /// </summary>
        public ProjectManager()
        {
            _validationService = new ValidationService();
            _fileService = new FileService();
        }

        /// <summary>
        /// Creates a new project with the specified parameters.
        /// </summary>
        public Project CreateProject(string name, string author, string description, string language = "ru-RU")
        {
            var project = new Project
            {
                Meta = new ProjectMeta
                {
                    Name = name,
                    Author = author,
                    Description = description,
                    Language = language,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow,
                    Version = "1.0.0"
                },
                Chapters = new List<Chapter>(),
                Characters = new List<Character>(),
                Notes = new List<Note>()
            };

            var errors = _validationService.ValidateProject(project);
            if (errors.Count > 0)
                throw new InvalidOperationException($"Project validation failed: {string.Join("; ", errors)}");

            CurrentProject = project;
            CurrentFilePath = null;
            OnProjectChanged();
            return project;
        }

        /// <summary>
        /// Saves the current project to the specified file path.
        /// </summary>
        public async Task SaveProjectAsync(string? filePath = null)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var path = filePath ?? CurrentFilePath;
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("File path must be specified for a new project.");

            await _fileService.SaveProjectAsync(CurrentProject, path);
            CurrentFilePath = path;
        }

        /// <summary>
        /// Loads a project from the specified file path.
        /// </summary>
        public async Task LoadProjectAsync(string filePath)
        {
            var project = await _fileService.LoadProjectAsync(filePath);

            var errors = _validationService.ValidateProject(project);
            if (errors.Count > 0)
                throw new InvalidOperationException($"Loaded project has validation errors: {string.Join("; ", errors)}");

            CurrentProject = project;
            CurrentFilePath = filePath;
            OnProjectChanged();
        }

        /// <summary>
        /// Adds a new chapter to the current project.
        /// </summary>
        public Chapter AddChapter(string title, string? content = null, int? index = null)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var chapter = new Chapter
            {
                Id = Guid.NewGuid(),
                Title = title,
                Content = content ?? string.Empty,
                Status = ChapterStatus.Draft,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            CurrentProject.AddChapter(chapter, index);
            OnChapterChanged(ChapterChangeType.Added, chapter);
            return chapter;
        }

        /// <summary>
        /// Removes a chapter by its ID.
        /// </summary>
        public bool RemoveChapter(Guid chapterId)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var chapter = CurrentProject.Chapters.FirstOrDefault(c => c.Id == chapterId);
            if (chapter == null) return false;

            var result = CurrentProject.RemoveChapter(chapterId);
            if (result)
                OnChapterChanged(ChapterChangeType.Removed, chapter);
            return result;
        }

        /// <summary>
        /// Moves a chapter from one position to another.
        /// </summary>
        public void MoveChapter(int fromIndex, int toIndex)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            CurrentProject.MoveChapter(fromIndex, toIndex);
            OnChapterChanged(ChapterChangeType.Moved, CurrentProject.Chapters[toIndex]);
        }

        /// <summary>
        /// Updates the content of a chapter.
        /// </summary>
        public void UpdateChapterContent(Guid chapterId, string content)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var chapter = CurrentProject.Chapters.FirstOrDefault(c => c.Id == chapterId);
            if (chapter == null)
                throw new ArgumentException($"Chapter with ID {chapterId} not found.");

            chapter.Content = content;
            chapter.ModifiedAt = DateTime.UtcNow;
            CurrentProject.UpdateStatistics();
            OnChapterChanged(ChapterChangeType.Modified, chapter);
        }

        /// <summary>
        /// Updates the title of a chapter.
        /// </summary>
        public void UpdateChapterTitle(Guid chapterId, string title)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var chapter = CurrentProject.Chapters.FirstOrDefault(c => c.Id == chapterId);
            if (chapter == null)
                throw new ArgumentException($"Chapter with ID {chapterId} not found.");

            chapter.Title = title;
            chapter.ModifiedAt = DateTime.UtcNow;
            OnChapterChanged(ChapterChangeType.Modified, chapter);
        }

        /// <summary>
        /// Updates the status of a chapter.
        /// </summary>
        public void UpdateChapterStatus(Guid chapterId, ChapterStatus status)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var chapter = CurrentProject.Chapters.FirstOrDefault(c => c.Id == chapterId);
            if (chapter == null)
                throw new ArgumentException($"Chapter with ID {chapterId} not found.");

            chapter.Status = status;
            chapter.ModifiedAt = DateTime.UtcNow;
            OnChapterChanged(ChapterChangeType.Modified, chapter);
        }

        /// <summary>
        /// Adds a new character to the current project.
        /// </summary>
        public Character AddCharacter(string name, string? description = null, string? notes = null, int? index = null)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var character = new Character
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description ?? string.Empty,
                Notes = notes ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            CurrentProject.AddCharacter(character, index);
            OnCharacterChanged(CharacterChangeType.Added, character);
            return character;
        }

        /// <summary>
        /// Removes a character by its ID.
        /// </summary>
        public bool RemoveCharacter(Guid characterId)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var character = CurrentProject.Characters.FirstOrDefault(c => c.Id == characterId);
            if (character == null) return false;

            var result = CurrentProject.RemoveCharacter(characterId);
            if (result)
                OnCharacterChanged(CharacterChangeType.Removed, character);
            return result;
        }

        /// <summary>
        /// Updates the name of a character.
        /// </summary>
        public void UpdateCharacterName(Guid characterId, string name)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var character = CurrentProject.Characters.FirstOrDefault(c => c.Id == characterId);
            if (character == null)
                throw new ArgumentException($"Character with ID {characterId} not found.");

            character.Name = name;
            character.ModifiedAt = DateTime.UtcNow;
            OnCharacterChanged(CharacterChangeType.Modified, character);
        }

        /// <summary>
        /// Updates the description of a character.
        /// </summary>
        public void UpdateCharacterDescription(Guid characterId, string description)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var character = CurrentProject.Characters.FirstOrDefault(c => c.Id == characterId);
            if (character == null)
                throw new ArgumentException($"Character with ID {characterId} not found.");

            character.Description = description;
            character.ModifiedAt = DateTime.UtcNow;
            OnCharacterChanged(CharacterChangeType.Modified, character);
        }

        /// <summary>
        /// Updates the notes of a character.
        /// </summary>
        public void UpdateCharacterNotes(Guid characterId, string notes)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var character = CurrentProject.Characters.FirstOrDefault(c => c.Id == characterId);
            if (character == null)
                throw new ArgumentException($"Character with ID {characterId} not found.");

            character.Notes = notes;
            character.ModifiedAt = DateTime.UtcNow;
            OnCharacterChanged(CharacterChangeType.Modified, character);
        }

        /// <summary>
        /// Adds a new note to the current project.
        /// </summary>
        public Note AddNote(string title, string? content = null, int? index = null)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var note = new Note
            {
                Id = Guid.NewGuid(),
                Title = title,
                Content = content ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            CurrentProject.AddNote(note, index);
            OnNoteChanged(NoteChangeType.Added, note);
            return note;
        }

        /// <summary>
        /// Removes a note by its ID.
        /// </summary>
        public bool RemoveNote(Guid noteId)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var note = CurrentProject.Notes.FirstOrDefault(n => n.Id == noteId);
            if (note == null) return false;

            var result = CurrentProject.RemoveNote(noteId);
            if (result)
                OnNoteChanged(NoteChangeType.Removed, note);
            return result;
        }

        /// <summary>
        /// Updates the title of a note.
        /// </summary>
        public void UpdateNoteTitle(Guid noteId, string title)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var note = CurrentProject.Notes.FirstOrDefault(n => n.Id == noteId);
            if (note == null)
                throw new ArgumentException($"Note with ID {noteId} not found.");

            note.Title = title;
            note.ModifiedAt = DateTime.UtcNow;
            OnNoteChanged(NoteChangeType.Modified, note);
        }

        /// <summary>
        /// Updates the content of a note.
        /// </summary>
        public void UpdateNoteContent(Guid noteId, string content)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var note = CurrentProject.Notes.FirstOrDefault(n => n.Id == noteId);
            if (note == null)
                throw new ArgumentException($"Note with ID {noteId} not found.");

            note.Content = content;
            note.ModifiedAt = DateTime.UtcNow;
            OnNoteChanged(NoteChangeType.Modified, note);
        }

        #region Picture Management

        /// <summary>
        /// Adds a new picture to the current project.
        /// </summary>
        public Picture AddPicture(string name, string filePath, int? index = null)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var picture = new Picture
            {
                Id = Guid.NewGuid(),
                Name = name,
                FilePath = filePath,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            CurrentProject.AddPicture(picture, index);
            OnPictureChanged(PictureChangeType.Added, picture);
            return picture;
        }

        /// <summary>
        /// Removes a picture by its ID.
        /// </summary>
        public bool RemovePicture(Guid pictureId)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var picture = CurrentProject.Pictures.FirstOrDefault(p => p.Id == pictureId);
            if (picture == null) return false;

            var result = CurrentProject.RemovePicture(pictureId);
            if (result)
                OnPictureChanged(PictureChangeType.Removed, picture);
            return result;
        }

        /// <summary>
        /// Updates the name of a picture.
        /// </summary>
        public void UpdatePictureName(Guid pictureId, string name)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var picture = CurrentProject.Pictures.FirstOrDefault(p => p.Id == pictureId);
            if (picture == null)
                throw new ArgumentException($"Picture with ID {pictureId} not found.");

            picture.Name = name;
            picture.ModifiedAt = DateTime.UtcNow;
            OnPictureChanged(PictureChangeType.Modified, picture);
        }

        /// <summary>
        /// Updates the description of a picture.
        /// </summary>
        public void UpdatePictureDescription(Guid pictureId, string description)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var picture = CurrentProject.Pictures.FirstOrDefault(p => p.Id == pictureId);
            if (picture == null)
                throw new ArgumentException($"Picture with ID {pictureId} not found.");

            picture.Description = description;
            picture.ModifiedAt = DateTime.UtcNow;
            OnPictureChanged(PictureChangeType.Modified, picture);
        }

        /// <summary>
        /// Updates the file path of a picture.
        /// </summary>
        public void UpdatePictureFilePath(Guid pictureId, string filePath)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            var picture = CurrentProject.Pictures.FirstOrDefault(p => p.Id == pictureId);
            if (picture == null)
                throw new ArgumentException($"Picture with ID {pictureId} not found.");

            picture.FilePath = filePath;
            picture.ModifiedAt = DateTime.UtcNow;
            OnPictureChanged(PictureChangeType.Modified, picture);
        }

        #endregion

        /// <summary>
        /// Updates the project metadata (name, author, description).
        /// </summary>
        public void UpdateProjectMeta(string name, string author, string description)
        {
            if (CurrentProject == null)
                throw new InvalidOperationException("No project is currently loaded.");

            CurrentProject.Meta.Name = name;
            CurrentProject.Meta.Author = author;
            CurrentProject.Meta.Description = description;
            CurrentProject.Meta.ModifiedAt = DateTime.UtcNow;
            OnProjectChanged();
        }

        /// <summary>
        /// Creates a new empty project.
        /// </summary>
        public void NewProject()
        {
            CurrentProject = null;
            CurrentFilePath = null;
            OnProjectChanged();
        }

        /// <summary>
        /// Gets validation errors for the current project.
        /// </summary>
        public List<string> GetValidationErrors()
        {
            if (CurrentProject == null)
                return new List<string> { "No project is currently loaded." };

            return _validationService.ValidateProject(CurrentProject);
        }

        /// <summary>
        /// Checks if a project is currently loaded.
        /// </summary>
        public bool HasProject => CurrentProject != null;

        private void OnProjectChanged()
        {
            ProjectChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnChapterChanged(ChapterChangeType changeType, Chapter chapter)
        {
            ChapterChanged?.Invoke(this, new ChapterEventArgs(changeType, chapter));
        }

        private void OnCharacterChanged(CharacterChangeType changeType, Character character)
        {
            CharacterChanged?.Invoke(this, new CharacterEventArgs(changeType, character));
        }

        private void OnNoteChanged(NoteChangeType changeType, Note note)
        {
            NoteChanged?.Invoke(this, new NoteEventArgs(changeType, note));
        }

        private void OnPictureChanged(PictureChangeType changeType, Picture picture)
        {
            PictureChanged?.Invoke(this, new PictureEventArgs(changeType, picture));
        }
    }

    /// <summary>
    /// Defines the type of chapter change.
    /// </summary>
    public enum ChapterChangeType
    {
        Added,
        Removed,
        Modified,
        Moved
    }

    /// <summary>
    /// Event arguments for chapter change events.
    /// </summary>
    public class ChapterEventArgs : EventArgs
    {
        public ChapterChangeType ChangeType { get; }
        public Chapter Chapter { get; }

        public ChapterEventArgs(ChapterChangeType changeType, Chapter chapter)
        {
            ChangeType = changeType;
            Chapter = chapter;
        }
    }

    /// <summary>
    /// Defines the type of character change.
    /// </summary>
    public enum CharacterChangeType
    {
        Added,
        Removed,
        Modified
    }

    /// <summary>
    /// Event arguments for character change events.
    /// </summary>
    public class CharacterEventArgs : EventArgs
    {
        public CharacterChangeType ChangeType { get; }
        public Character Character { get; }

        public CharacterEventArgs(CharacterChangeType changeType, Character character)
        {
            ChangeType = changeType;
            Character = character;
        }
    }

    /// <summary>
    /// Defines the type of note change.
    /// </summary>
    public enum NoteChangeType
    {
        Added,
        Removed,
        Modified
    }

    /// <summary>
    /// Event arguments for note change events.
    /// </summary>
    public class NoteEventArgs : EventArgs
    {
        public NoteChangeType ChangeType { get; }
        public Note Note { get; }

        public NoteEventArgs(NoteChangeType changeType, Note note)
        {
            ChangeType = changeType;
            Note = note;
        }
    }

    /// <summary>
    /// Defines the type of picture change.
    /// </summary>
    public enum PictureChangeType
    {
        Added,
        Removed,
        Modified
    }

    /// <summary>
    /// Event arguments for picture change events.
    /// </summary>
    public class PictureEventArgs : EventArgs
    {
        public PictureChangeType ChangeType { get; }
        public Picture Picture { get; }

        public PictureEventArgs(PictureChangeType changeType, Picture picture)
        {
            ChangeType = changeType;
            Picture = picture;
        }
    }
}