using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.Win32;
using SlovoV2.Models;
using SlovoV2.Services;

namespace SlovoV2.ViewModels
{
    /// <summary>
    /// Main ViewModel for the application window.
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly ProjectManager _projectManager;
        private readonly LocalizationService _localization;
        private readonly ValidationService _validationService;

        private string _projectName = string.Empty;
        private string _author = string.Empty;
        private string _description = string.Empty;
        private string _version = "1.0.0";
        private string _createdAt = string.Empty;
        private string _modifiedAt = string.Empty;
        private string _totalWords = "0";
        private string _totalChars = "0";
        private string _totalCharsNoSpaces = "0";
        private string _totalAuthorSheets = "0";
        private string _statusText = string.Empty;
        private ChapterViewModel? _selectedChapter;
        private CharacterViewModel? _selectedCharacter;
        private NoteViewModel? _selectedNote;
        private PictureViewModel? _selectedPicture;
        private bool _hasProject;
        private string _currentLanguage = "ru-RU";
        private int _selectedTabIndex;

        /// <summary>
        /// Gets the collection of chapters for display.
        /// </summary>
        public ObservableCollection<ChapterViewModel> Chapters { get; } = new ObservableCollection<ChapterViewModel>();

        /// <summary>
        /// Gets the collection of characters for display.
        /// </summary>
        public ObservableCollection<CharacterViewModel> Characters { get; } = new ObservableCollection<CharacterViewModel>();

        /// <summary>
        /// Gets the collection of notes for display.
        /// </summary>
        public ObservableCollection<NoteViewModel> Notes { get; } = new ObservableCollection<NoteViewModel>();

        /// <summary>
        /// Gets the collection of pictures for display.
        /// </summary>
        public ObservableCollection<PictureViewModel> Pictures { get; } = new ObservableCollection<PictureViewModel>();

        /// <summary>
        /// Gets the localization service.
        /// </summary>
        public LocalizationService Localization => _localization;

        #region Properties

        public string ProjectName
        {
            get => _projectName;
            set => SetProperty(ref _projectName, value);
        }

        public string Author
        {
            get => _author;
            set => SetProperty(ref _author, value);
        }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string Version
        {
            get => _version;
            set => SetProperty(ref _version, value);
        }

        public string CreatedAt
        {
            get => _createdAt;
            set => SetProperty(ref _createdAt, value);
        }

        public string ModifiedAt
        {
            get => _modifiedAt;
            set => SetProperty(ref _modifiedAt, value);
        }

        public string TotalWords
        {
            get => _totalWords;
            set => SetProperty(ref _totalWords, value);
        }

        public string TotalChars
        {
            get => _totalChars;
            set => SetProperty(ref _totalChars, value);
        }

        public string TotalCharsNoSpaces
        {
            get => _totalCharsNoSpaces;
            set => SetProperty(ref _totalCharsNoSpaces, value);
        }

        public string TotalAuthorSheets
        {
            get => _totalAuthorSheets;
            set => SetProperty(ref _totalAuthorSheets, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ChapterViewModel? SelectedChapter
        {
            get => _selectedChapter;
            set
            {
                if (SetProperty(ref _selectedChapter, value))
                {
                    OnPropertyChanged(nameof(CanEditChapter));
                    OnPropertyChanged(nameof(CanDeleteChapter));
                }
            }
        }

        public CharacterViewModel? SelectedCharacter
        {
            get => _selectedCharacter;
            set
            {
                if (SetProperty(ref _selectedCharacter, value))
                {
                    OnPropertyChanged(nameof(CanDeleteCharacter));
                }
            }
        }

        public NoteViewModel? SelectedNote
        {
            get => _selectedNote;
            set
            {
                if (SetProperty(ref _selectedNote, value))
                {
                    OnPropertyChanged(nameof(CanDeleteNote));
                }
            }
        }

        public PictureViewModel? SelectedPicture
        {
            get => _selectedPicture;
            set
            {
                if (SetProperty(ref _selectedPicture, value))
                {
                    OnPropertyChanged(nameof(CanDeletePicture));
                }
            }
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set => SetProperty(ref _selectedTabIndex, value);
        }

        public bool HasProject
        {
            get => _hasProject;
            set
            {
                if (SetProperty(ref _hasProject, value))
                {
                    OnPropertyChanged(nameof(CanEditChapter));
                    OnPropertyChanged(nameof(CanDeleteChapter));
                    OnPropertyChanged(nameof(CanDeleteCharacter));
                    OnPropertyChanged(nameof(CanDeleteNote));
                    OnPropertyChanged(nameof(CanDeletePicture));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (SetProperty(ref _currentLanguage, value))
                {
                    _localization.CurrentCulture = value;
                    OnPropertyChanged(nameof(Localization));
                    RefreshUI();
                }
            }
        }

        public bool CanEditChapter => HasProject && SelectedChapter != null;
        public bool CanDeleteChapter => HasProject && SelectedChapter != null;
        public bool CanDeleteCharacter => HasProject && SelectedCharacter != null;
        public bool CanDeleteNote => HasProject && SelectedNote != null;
        public bool CanDeletePicture => HasProject && SelectedPicture != null;

        /// <summary>
        /// Gets the number of chapters (for the project info dialog).
        /// </summary>
        public int ChaptersCount => Chapters.Count;

        #endregion

        #region Commands

        public ICommand NewProjectCommand { get; }
        public ICommand OpenProjectCommand { get; }
        public ICommand SaveProjectCommand { get; }
        public ICommand SaveAsCommand { get; }
        public ICommand AddChapterCommand { get; }
        public ICommand DeleteChapterCommand { get; }
        public ICommand MoveChapterUpCommand { get; }
        public ICommand MoveChapterDownCommand { get; }
        public ICommand SwitchLanguageCommand { get; }
        public ICommand EditProjectCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand AddCharacterCommand { get; }
        public ICommand DeleteCharacterCommand { get; }
        public ICommand AddNoteCommand { get; }
        public ICommand DeleteNoteCommand { get; }
        public ICommand AddPictureCommand { get; }
        public ICommand DeletePictureCommand { get; }
        public ICommand OpenPictureCommand { get; }
        public ICommand OpenChapterCommand { get; }
        public ICommand OpenCharacterCommand { get; }
        public ICommand OpenNoteCommand { get; }
        public ICommand OpenProjectInfoCommand { get; }

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="MainViewModel"/> class.
        /// </summary>
        public MainViewModel()
        {
            _projectManager = new ProjectManager();
            _localization = new LocalizationService();
            _validationService = new ValidationService();

            _projectManager.ProjectChanged += OnProjectChanged;
            _projectManager.ChapterChanged += OnChapterChanged;
            _projectManager.CharacterChanged += OnCharacterChanged;
            _projectManager.NoteChanged += OnNoteChanged;
            _projectManager.PictureChanged += OnPictureChanged;

            NewProjectCommand = new RelayCommand(ExecuteNewProject);
            OpenProjectCommand = new RelayCommand(async _ => await ExecuteOpenProject());
            SaveProjectCommand = new RelayCommand(async _ => await ExecuteSaveProject(), _ => HasProject);
            SaveAsCommand = new RelayCommand(async _ => await ExecuteSaveAs(), _ => HasProject);
            AddChapterCommand = new RelayCommand(ExecuteAddChapter, _ => HasProject);
            DeleteChapterCommand = new RelayCommand(ExecuteDeleteChapter, _ => CanDeleteChapter);
            MoveChapterUpCommand = new RelayCommand(ExecuteMoveChapterUp, _ => CanMoveUp());
            MoveChapterDownCommand = new RelayCommand(ExecuteMoveChapterDown, _ => CanMoveDown());
            EditProjectCommand = new RelayCommand(ExecuteEditProject, _ => HasProject);
            SwitchLanguageCommand = new RelayCommand(ExecuteSwitchLanguage);
            ExitCommand = new RelayCommand(_ => System.Windows.Application.Current.Shutdown());
            AddCharacterCommand = new RelayCommand(ExecuteAddCharacter, _ => HasProject);
            DeleteCharacterCommand = new RelayCommand(ExecuteDeleteCharacter, _ => CanDeleteCharacter);
            AddNoteCommand = new RelayCommand(ExecuteAddNote, _ => HasProject);
            DeleteNoteCommand = new RelayCommand(ExecuteDeleteNote, _ => CanDeleteNote);
            AddPictureCommand = new RelayCommand(ExecuteAddPicture, _ => HasProject);
            DeletePictureCommand = new RelayCommand(ExecuteDeletePicture, _ => CanDeletePicture);
            OpenPictureCommand = new RelayCommand(ExecuteOpenPicture, _ => CanDeletePicture);
            OpenChapterCommand = new RelayCommand(ExecuteOpenChapter, _ => CanEditChapter);
            OpenCharacterCommand = new RelayCommand(ExecuteOpenCharacter, _ => CanDeleteCharacter);
            OpenNoteCommand = new RelayCommand(ExecuteOpenNote, _ => CanDeleteNote);
            OpenProjectInfoCommand = new RelayCommand(ExecuteOpenProjectInfo, _ => HasProject);

            StatusText = _localization["NoProject"];
        }

        private void ExecuteNewProject(object? parameter)
        {
            var dialog = new Views.NewProjectDialog();
            if (dialog.ShowDialog() == true)
            {
                var vm = dialog.DataContext as NewProjectViewModel;
                if (vm != null)
                {
                    try
                    {
                        _projectManager.CreateProject(vm.ProjectName, vm.Author, vm.Description, CurrentLanguage);
                        StatusText = _localization["Success"] + $": {_localization["NewProject"]}";
                    }
                    catch (Exception ex)
                    {
                        StatusText = $"{_localization["Error"]}: {ex.Message}";
                    }
                }
            }
        }

        private async Task ExecuteOpenProject()
        {
            var dialog = new OpenFileDialog
            {
                Filter = _localization["FileFilter"],
                DefaultExt = ".slovoproj"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _projectManager.LoadProjectAsync(dialog.FileName);
                    StatusText = $"{_localization["Success"]}: {dialog.FileName}";
                }
                catch (Exception ex)
                {
                    StatusText = $"{_localization["Error"]}: {ex.Message}";
                }
            }
        }

        private async Task ExecuteSaveProject()
        {
            if (!_projectManager.HasProject) return;

            try
            {
                if (_projectManager.CurrentFilePath == null)
                {
                    await ExecuteSaveAs();
                    return;
                }

                await _projectManager.SaveProjectAsync();
                StatusText = $"{_localization["Success"]}: {_localization["SaveProject"]}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private async Task ExecuteSaveAs()
        {
            if (!_projectManager.HasProject) return;

            var dialog = new SaveFileDialog
            {
                Filter = _localization["FileFilter"],
                DefaultExt = ".slovoproj",
                FileName = $"{_projectManager.CurrentProject?.Meta.Name ?? "project"}.slovoproj"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    await _projectManager.SaveProjectAsync(dialog.FileName);
                    StatusText = $"{_localization["Success"]}: {dialog.FileName}";
                }
                catch (Exception ex)
                {
                    StatusText = $"{_localization["Error"]}: {ex.Message}";
                }
            }
        }

        private void ExecuteAddChapter(object? parameter)
        {
            if (!_projectManager.HasProject) return;

            try
            {
                var chapter = _projectManager.AddChapter(
                    _localization["ChapterTitle"],
                    string.Empty,
                    Chapters.Count);

                StatusText = $"{_localization["AddChapter"]}: {chapter.Title}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private void ExecuteDeleteChapter(object? parameter)
        {
            if (!CanDeleteChapter || SelectedChapter == null) return;

            // Show a dialog asking whether to export the chapter to .docx before deleting
            var result = MessageBox.Show(
                _localization["DeleteChapterWithExport"],
                _localization["DeleteChapter"],
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Cancel)
                return;

            if (result == MessageBoxResult.Yes)
            {
                // Export to .docx first
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Word Documents (*.docx)|*.docx",
                    Title = _localization["DeleteChapterWithExport"],
                    FileName = $"{SelectedChapter.Title}.docx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    try
                    {
                        // Create a FlowDocument from the chapter's XAML content
                        var document = new FlowDocument();
                        if (!string.IsNullOrEmpty(SelectedChapter.Content))
                        {
                            var trimmed = SelectedChapter.Content.TrimStart();
                            if (trimmed.StartsWith("<FlowDocument", StringComparison.Ordinal) ||
                                trimmed.StartsWith("<Section", StringComparison.Ordinal))
                            {
                                try
                                {
                                    var xamlBytes = System.Text.Encoding.UTF8.GetBytes(SelectedChapter.Content);
                                    using var stream = new MemoryStream(xamlBytes);
                                    var range = new TextRange(document.ContentStart, document.ContentEnd);
                                    range.Load(stream, DataFormats.Xaml);
                                }
                                catch
                                {
                                    // Fallback to plain text
                                    var paragraph = new Paragraph();
                                    paragraph.Inlines.Add(new Run(SelectedChapter.Content));
                                    document.Blocks.Add(paragraph);
                                }
                            }
                            else
                            {
                                var paragraph = new Paragraph();
                                paragraph.Inlines.Add(new Run(SelectedChapter.Content));
                                document.Blocks.Add(paragraph);
                            }
                        }

                        DocxService.ExportToDocx(document, saveDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        var continueResult = MessageBox.Show(
                            $"Ошибка экспорта: {ex.Message}\n\nВсё равно удалить главу?",
                            _localization["Error"],
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Error);

                        if (continueResult == MessageBoxResult.No)
                            return;
                    }
                }
                else
                {
                    // User cancelled the save dialog
                    return;
                }
            }

            try
            {
                _projectManager.RemoveChapter(SelectedChapter.Chapter.Id);
                StatusText = $"{_localization["DeleteChapter"]}: {SelectedChapter.Title}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private void ExecuteMoveChapterUp(object? parameter)
        {
            if (SelectedChapter == null || !CanMoveUp()) return;

            var index = Chapters.IndexOf(SelectedChapter);
            _projectManager.MoveChapter(index, index - 1);
        }

        private void ExecuteMoveChapterDown(object? parameter)
        {
            if (SelectedChapter == null || !CanMoveDown()) return;

            var index = Chapters.IndexOf(SelectedChapter);
            _projectManager.MoveChapter(index, index + 1);
        }

        private void ExecuteEditProject(object? parameter)
        {
            if (!_projectManager.HasProject) return;

            var project = _projectManager.CurrentProject!;
            var dialog = new Views.EditProjectDialog(project.Meta.Name, project.Meta.Author, project.Meta.Description);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _projectManager.UpdateProjectMeta(dialog.ProjectName, dialog.Author, dialog.Description);
                    StatusText = $"{_localization["Success"]}: {_localization["EditProject"]}";
                }
                catch (Exception ex)
                {
                    StatusText = $"{_localization["Error"]}: {ex.Message}";
                }
            }
        }

        private void ExecuteSwitchLanguage(object? parameter)
        {
            CurrentLanguage = CurrentLanguage == "ru-RU" ? "en-US" : "ru-RU";
        }

        private void ExecuteAddCharacter(object? parameter)
        {
            if (!_projectManager.HasProject) return;

            try
            {
                var character = _projectManager.AddCharacter(
                    _localization["CharacterName"],
                    string.Empty,
                    string.Empty,
                    Characters.Count);

                StatusText = $"{_localization["AddCharacter"]}: {character.Name}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private void ExecuteDeleteCharacter(object? parameter)
        {
            if (!CanDeleteCharacter || SelectedCharacter == null) return;

            try
            {
                _projectManager.RemoveCharacter(SelectedCharacter.Character.Id);
                StatusText = $"{_localization["DeleteCharacter"]}: {SelectedCharacter.Name}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private void ExecuteAddNote(object? parameter)
        {
            if (!_projectManager.HasProject) return;

            try
            {
                var note = _projectManager.AddNote(
                    _localization["NoteTitle"],
                    string.Empty,
                    Notes.Count);

                StatusText = $"{_localization["AddNote"]}: {note.Title}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private void ExecuteDeleteNote(object? parameter)
        {
            if (!CanDeleteNote || SelectedNote == null) return;

            try
            {
                _projectManager.RemoveNote(SelectedNote.Note.Id);
                StatusText = $"{_localization["DeleteNote"]}: {SelectedNote.Title}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        #region Picture Commands

        private void ExecuteAddPicture(object? parameter)
        {
            if (!_projectManager.HasProject) return;

            // First, show a dialog to enter picture name and description
            var addDialog = new Views.AddPictureDialog();
            if (addDialog.ShowDialog() != true)
                return;

            var pictureName = addDialog.PictureName;
            var pictureDescription = addDialog.PictureDescription;

            // Then, show a file dialog to select the image file
            var fileDialog = new OpenFileDialog
            {
                Filter = _localization["PictureFileFilter"],
                Title = _localization["SelectPictureFile"]
            };

            if (fileDialog.ShowDialog() == true)
            {
                try
                {
                    var picture = _projectManager.AddPicture(pictureName, fileDialog.FileName, Pictures.Count);
                    // Update the description after adding
                    _projectManager.UpdatePictureDescription(picture.Id, pictureDescription);
                    StatusText = $"{_localization["AddPicture"]}: {picture.Name}";
                }
                catch (Exception ex)
                {
                    StatusText = $"{_localization["Error"]}: {ex.Message}";
                }
            }
        }

        private void ExecuteDeletePicture(object? parameter)
        {
            if (!CanDeletePicture || SelectedPicture == null) return;

            try
            {
                _projectManager.RemovePicture(SelectedPicture.Picture.Id);
                StatusText = $"{_localization["DeletePicture"]}: {SelectedPicture.Name}";
            }
            catch (Exception ex)
            {
                StatusText = $"{_localization["Error"]}: {ex.Message}";
            }
        }

        private void ExecuteOpenPicture(object? parameter)
        {
            if (SelectedPicture == null) return;

            var dialog = new Views.PictureViewerDialog(SelectedPicture);
            dialog.ShowDialog();
        }

        #endregion

        private void ExecuteOpenChapter(object? parameter)
        {
            if (SelectedChapter == null) return;

            // Get the project language for spell checking in the editor
            var language = _projectManager.CurrentProject?.Meta.Language ?? "ru-RU";

            var dialog = new Views.ChapterEditorDialog(SelectedChapter, onSave: () =>
            {
                // Save the project to disk
                _ = ExecuteSaveProject();
            }, language: language);
            dialog.Show();
        }

        private void ExecuteOpenCharacter(object? parameter)
        {
            if (SelectedCharacter == null) return;

            var dialog = new Views.CharacterEditorDialog(SelectedCharacter);
            dialog.ShowDialog();
        }

        private void ExecuteOpenNote(object? parameter)
        {
            if (SelectedNote == null) return;

            var dialog = new Views.NoteEditorDialog(SelectedNote);
            dialog.ShowDialog();
        }

        private void ExecuteOpenProjectInfo(object? parameter)
        {
            var dialog = new Views.ProjectInfoDialog(this);
            dialog.ShowDialog();
        }

        private bool CanMoveUp()
        {
            return SelectedChapter != null && Chapters.IndexOf(SelectedChapter) > 0;
        }

        private bool CanMoveDown()
        {
            return SelectedChapter != null && Chapters.IndexOf(SelectedChapter) < Chapters.Count - 1;
        }

        private void OnProjectChanged(object? sender, EventArgs e)
        {
            RefreshFromProject();
        }

        private void OnChapterChanged(object? sender, ChapterEventArgs e)
        {
            RefreshChapters();
        }

        private void OnCharacterChanged(object? sender, CharacterEventArgs e)
        {
            RefreshCharacters();
        }

        private void OnNoteChanged(object? sender, NoteEventArgs e)
        {
            RefreshNotes();
        }

        private void OnPictureChanged(object? sender, PictureEventArgs e)
        {
            RefreshPictures();
        }

        private void RefreshFromProject()
        {
            if (_projectManager.CurrentProject == null)
            {
                HasProject = false;
                ProjectName = string.Empty;
                Author = string.Empty;
                Description = string.Empty;
                Version = string.Empty;
                CreatedAt = string.Empty;
                ModifiedAt = string.Empty;
                TotalWords = "0";
                TotalChars = "0";
                TotalCharsNoSpaces = "0";
                TotalAuthorSheets = "0";
                Chapters.Clear();
                Characters.Clear();
                Notes.Clear();
                StatusText = _localization["NoProject"];
                return;
            }

            HasProject = true;
            var project = _projectManager.CurrentProject;
            var meta = project.Meta;

            ProjectName = meta.Name;
            Author = meta.Author;
            Description = meta.Description;
            Version = meta.Version;
            CreatedAt = meta.CreatedAt.ToString("g");
            ModifiedAt = meta.ModifiedAt.ToString("g");
            TotalWords = meta.TotalWordCount.ToString("N0");
            TotalChars = meta.TotalCharacterCount.ToString("N0");
            TotalCharsNoSpaces = meta.TotalCharacterCountWithoutSpaces.ToString("N0");
            TotalAuthorSheets = meta.TotalAuthorSheets.ToString("F2");

            RefreshChapters();
            RefreshCharacters();
            RefreshNotes();
            RefreshPictures();
        }

        private void RefreshChapters()
        {
            // Save selected chapter ID to restore after refresh
            var selectedId = SelectedChapter?.Chapter.Id;

            Chapters.Clear();
            if (_projectManager.CurrentProject == null) return;

            foreach (var chapter in _projectManager.CurrentProject.Chapters)
            {
                var vm = new ChapterViewModel(chapter, _localization,
                    onTitleChanged: ch =>
                    {
                        _projectManager.UpdateChapterTitle(ch.Id, ch.Title);
                        RefreshChapters();
                    },
                    onContentChanged: ch =>
                    {
                        _projectManager.UpdateChapterContent(ch.Id, ch.Content);
                        TotalWords = _projectManager.CurrentProject.Meta.TotalWordCount.ToString("N0");
                        TotalChars = _projectManager.CurrentProject.Meta.TotalCharacterCount.ToString("N0");
                        TotalCharsNoSpaces = _projectManager.CurrentProject.Meta.TotalCharacterCountWithoutSpaces.ToString("N0");
                        TotalAuthorSheets = _projectManager.CurrentProject.Meta.TotalAuthorSheets.ToString("F2");
                    });

                Chapters.Add(vm);

                // Restore selection
                if (selectedId.HasValue && chapter.Id == selectedId.Value)
                {
                    SelectedChapter = vm;
                }
            }

            TotalWords = _projectManager.CurrentProject.Meta.TotalWordCount.ToString("N0");
            TotalChars = _projectManager.CurrentProject.Meta.TotalCharacterCount.ToString("N0");
            TotalCharsNoSpaces = _projectManager.CurrentProject.Meta.TotalCharacterCountWithoutSpaces.ToString("N0");
            TotalAuthorSheets = _projectManager.CurrentProject.Meta.TotalAuthorSheets.ToString("F2");
        }

        private void RefreshCharacters()
        {
            var selectedId = SelectedCharacter?.Character.Id;

            Characters.Clear();
            if (_projectManager.CurrentProject == null) return;

            foreach (var character in _projectManager.CurrentProject.Characters)
            {
                var vm = new CharacterViewModel(character, _localization,
                    onNameChanged: ch =>
                    {
                        _projectManager.UpdateCharacterName(ch.Id, ch.Name);
                    },
                    onDescriptionChanged: ch =>
                    {
                        _projectManager.UpdateCharacterDescription(ch.Id, ch.Description);
                    },
                    onNotesChanged: ch =>
                    {
                        _projectManager.UpdateCharacterNotes(ch.Id, ch.Notes);
                    });

                Characters.Add(vm);

                if (selectedId.HasValue && character.Id == selectedId.Value)
                {
                    SelectedCharacter = vm;
                }
            }
        }

        private void RefreshNotes()
        {
            var selectedId = SelectedNote?.Note.Id;

            Notes.Clear();
            if (_projectManager.CurrentProject == null) return;

            foreach (var note in _projectManager.CurrentProject.Notes)
            {
                var vm = new NoteViewModel(note, _localization,
                    onTitleChanged: n =>
                    {
                        _projectManager.UpdateNoteTitle(n.Id, n.Title);
                    },
                    onContentChanged: n =>
                    {
                        _projectManager.UpdateNoteContent(n.Id, n.Content);
                    });

                Notes.Add(vm);

                if (selectedId.HasValue && note.Id == selectedId.Value)
                {
                    SelectedNote = vm;
                }
            }
        }

        private void RefreshPictures()
        {
            var selectedId = SelectedPicture?.Picture.Id;

            Pictures.Clear();
            if (_projectManager.CurrentProject == null) return;

            foreach (var picture in _projectManager.CurrentProject.Pictures)
            {
                var vm = new PictureViewModel(picture, _localization,
                    onNameChanged: p =>
                    {
                        _projectManager.UpdatePictureName(p.Id, p.Name);
                    },
                    onDescriptionChanged: p =>
                    {
                        _projectManager.UpdatePictureDescription(p.Id, p.Description);
                    });

                Pictures.Add(vm);

                if (selectedId.HasValue && picture.Id == selectedId.Value)
                {
                    SelectedPicture = vm;
                }
            }
        }

        private void RefreshUI()
        {
            OnPropertyChanged(nameof(Localization));
            RefreshFromProject();
        }
    }

    /// <summary>
    /// ViewModel for a single chapter displayed in the list.
    /// </summary>
    public class ChapterViewModel : BaseViewModel
    {
        private readonly LocalizationService _localization;
        private readonly Action<Chapter>? _onTitleChanged;
        private readonly Action<Chapter>? _onContentChanged;
        private string _title;
        private string _content;
        private ChapterStatus _status;
        private string _notes;

        public Chapter Chapter { get; }

        public string Title
        {
            get => _title;
            set
            {
                if (SetProperty(ref _title, value))
                {
                    Chapter.Title = value;
                    Chapter.ModifiedAt = DateTime.UtcNow;
                    _onTitleChanged?.Invoke(Chapter);
                }
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                if (SetProperty(ref _content, value))
                {
                    // Store XAML in Chapter.Content for persistence
                    Chapter.Content = value;
                    Chapter.ModifiedAt = DateTime.UtcNow;
                    OnPropertyChanged(nameof(WordCount));
                    OnPropertyChanged(nameof(CharacterCount));
                    OnPropertyChanged(nameof(CharacterCountWithoutSpaces));
                    OnPropertyChanged(nameof(AuthorSheets));
                    _onContentChanged?.Invoke(Chapter);
                }
            }
        }

        /// <summary>
        /// Extracts plain text from XAML-formatted FlowDocument content for statistics.
        /// </summary>
        private static string ExtractPlainText(string xamlContent)
        {
            if (string.IsNullOrEmpty(xamlContent)) return string.Empty;
            try
            {
                using var xmlReader = System.Xml.XmlReader.Create(new StringReader(xamlContent));
                var doc = (FlowDocument)XamlReader.Load(xmlReader);
                return new TextRange(doc.ContentStart, doc.ContentEnd).Text;
            }
            catch
            {
                // Fallback: if it's not valid XAML, treat as plain text
                return xamlContent;
            }
        }

        public ChapterStatus Status
        {
            get => _status;
            set
            {
                if (SetProperty(ref _status, value))
                {
                    Chapter.Status = value;
                    Chapter.ModifiedAt = DateTime.UtcNow;
                    OnPropertyChanged(nameof(StatusDisplay));
                }
            }
        }

        public string Notes
        {
            get => _notes;
            set
            {
                if (SetProperty(ref _notes, value))
                {
                    Chapter.Notes = value;
                }
            }
        }

        public string StatusDisplay => _status switch
        {
            ChapterStatus.Draft => _localization["Draft"],
            ChapterStatus.InProgress => _localization["InProgress"],
            ChapterStatus.Completed => _localization["Completed"],
            ChapterStatus.Archived => _localization["Archived"],
            _ => _status.ToString()
        };

        public int WordCount
        {
            get
            {
                var text = ExtractPlainText(_content);
                return string.IsNullOrWhiteSpace(text) ? 0 : text.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries).Length;
            }
        }

        public int CharacterCount
        {
            get
            {
                var text = ExtractPlainText(_content);
                return text?.Length ?? 0;
            }
        }

        public int CharacterCountWithoutSpaces
        {
            get
            {
                var text = ExtractPlainText(_content);
                return string.IsNullOrEmpty(text) ? 0 : text.Count(c => !char.IsWhiteSpace(c));
            }
        }

        public double AuthorSheets
        {
            get
            {
                var noSpaces = CharacterCountWithoutSpaces;
                return noSpaces > 0 ? Math.Round(noSpaces / 40_000.0, 2) : 0;
            }
        }

        public ChapterViewModel(Chapter chapter, LocalizationService localization,
            Action<Chapter>? onTitleChanged = null, Action<Chapter>? onContentChanged = null)
        {
            Chapter = chapter;
            _localization = localization;
            _onTitleChanged = onTitleChanged;
            _onContentChanged = onContentChanged;
            _title = chapter.Title;
            _content = chapter.Content;
            _status = chapter.Status;
            _notes = chapter.Notes;
        }
    }

    /// <summary>
    /// ViewModel for a single character displayed in the list.
    /// </summary>
    public class CharacterViewModel : BaseViewModel
    {
        private readonly LocalizationService _localization;
        private readonly Action<Character>? _onNameChanged;
        private readonly Action<Character>? _onDescriptionChanged;
        private readonly Action<Character>? _onNotesChanged;
        private string _name;
        private string _description;
        private string _notes;

        public Character Character { get; }

        public string Name
        {
            get => _name;
            set
            {
                if (SetProperty(ref _name, value))
                {
                    Character.Name = value;
                    Character.ModifiedAt = DateTime.UtcNow;
                    _onNameChanged?.Invoke(Character);
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (SetProperty(ref _description, value))
                {
                    Character.Description = value;
                    Character.ModifiedAt = DateTime.UtcNow;
                    _onDescriptionChanged?.Invoke(Character);
                }
            }
        }

        public string Notes
        {
            get => _notes;
            set
            {
                if (SetProperty(ref _notes, value))
                {
                    Character.Notes = value;
                    Character.ModifiedAt = DateTime.UtcNow;
                    _onNotesChanged?.Invoke(Character);
                }
            }
        }

        public CharacterViewModel(Character character, LocalizationService localization,
            Action<Character>? onNameChanged = null,
            Action<Character>? onDescriptionChanged = null,
            Action<Character>? onNotesChanged = null)
        {
            Character = character;
            _localization = localization;
            _onNameChanged = onNameChanged;
            _onDescriptionChanged = onDescriptionChanged;
            _onNotesChanged = onNotesChanged;
            _name = character.Name;
            _description = character.Description;
            _notes = character.Notes;
        }
    }

    /// <summary>
    /// ViewModel for a single note displayed in the list.
    /// </summary>
    public class NoteViewModel : BaseViewModel
    {
        private readonly LocalizationService _localization;
        private readonly Action<Note>? _onTitleChanged;
        private readonly Action<Note>? _onContentChanged;
        private string _title;
        private string _content;

        public Note Note { get; }

        public string Title
        {
            get => _title;
            set
            {
                if (SetProperty(ref _title, value))
                {
                    Note.Title = value;
                    Note.ModifiedAt = DateTime.UtcNow;
                    _onTitleChanged?.Invoke(Note);
                }
            }
        }

        public string Content
        {
            get => _content;
            set
            {
                if (SetProperty(ref _content, value))
                {
                    Note.Content = value;
                    Note.ModifiedAt = DateTime.UtcNow;
                    _onContentChanged?.Invoke(Note);
                }
            }
        }

        public NoteViewModel(Note note, LocalizationService localization,
            Action<Note>? onTitleChanged = null,
            Action<Note>? onContentChanged = null)
        {
            Note = note;
            _localization = localization;
            _onTitleChanged = onTitleChanged;
            _onContentChanged = onContentChanged;
            _title = note.Title;
            _content = note.Content;
        }
    }

    /// <summary>
    /// ViewModel for a single picture displayed in the list.
    /// </summary>
    public class PictureViewModel : BaseViewModel
    {
        private readonly LocalizationService _localization;
        private readonly Action<Picture>? _onNameChanged;
        private readonly Action<Picture>? _onDescriptionChanged;
        private string _name;
        private string _description;
        private string _filePath;

        public Picture Picture { get; }

        public string Name
        {
            get => _name;
            set
            {
                if (SetProperty(ref _name, value))
                {
                    Picture.Name = value;
                    Picture.ModifiedAt = DateTime.UtcNow;
                    _onNameChanged?.Invoke(Picture);
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (SetProperty(ref _description, value))
                {
                    Picture.Description = value;
                    Picture.ModifiedAt = DateTime.UtcNow;
                    _onDescriptionChanged?.Invoke(Picture);
                }
            }
        }

        public string FilePath
        {
            get => _filePath;
            set
            {
                if (SetProperty(ref _filePath, value))
                {
                    Picture.FilePath = value;
                    Picture.ModifiedAt = DateTime.UtcNow;
                }
            }
        }

        public PictureViewModel(Picture picture, LocalizationService localization,
            Action<Picture>? onNameChanged = null,
            Action<Picture>? onDescriptionChanged = null)
        {
            Picture = picture;
            _localization = localization;
            _onNameChanged = onNameChanged;
            _onDescriptionChanged = onDescriptionChanged;
            _name = picture.Name;
            _description = picture.Description;
            _filePath = picture.FilePath;
        }
    }
}