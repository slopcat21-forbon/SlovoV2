using System.Globalization;
using System.Reflection;
using System.Resources;

namespace SlovoV2.Services
{
    /// <summary>
    /// Provides localization support for the application.
    /// Supports Russian and English languages.
    /// </summary>
    public class LocalizationService
    {
        private static readonly Dictionary<string, Dictionary<string, string>> _strings = new()
        {
            ["ru-RU"] = new Dictionary<string, string>
            {
                ["AppTitle"] = "Слово — творческая мастерская",
                ["NewProject"] = "Новый проект",
                ["OpenProject"] = "Открыть проект",
                ["SaveProject"] = "Сохранить проект",
                ["SaveAs"] = "Сохранить как...",
                ["Exit"] = "Выход",
                ["ProjectName"] = "Название проекта",
                ["Author"] = "Автор",
                ["Description"] = "Описание",
                ["Language"] = "Язык",
                ["CreatedAt"] = "Дата создания",
                ["ModifiedAt"] = "Дата изменения",
                ["Version"] = "Версия",
                ["Chapters"] = "Главы",
                ["AddChapter"] = "Добавить главу",
                ["DeleteChapter"] = "Удалить главу",
                ["MoveUp"] = "Вверх",
                ["MoveDown"] = "Вниз",
                ["ChapterTitle"] = "Заголовок главы",
                ["ChapterContent"] = "Содержание главы",
                ["ChapterStatus"] = "Статус",
                ["Draft"] = "Черновик",
                ["InProgress"] = "В работе",
                ["Completed"] = "Завершено",
                ["Archived"] = "Архив",
                ["WordCount"] = "Количество слов",
                ["CharacterCount"] = "Количество символов",
                ["TotalWordCount"] = "Всего слов",
                ["TotalCharacterCount"] = "Всего символов",
                ["TotalCharsNoSpaces"] = "Символов без пробелов",
                ["TotalAuthorSheets"] = "Авторских листов",
                ["AuthorSheetShort"] = "авт. лист",
                ["ProjectInfo"] = "Информация о проекте",
                ["ChapterEditor"] = "Редактор глав",
                ["Toolbar"] = "Панель инструментов",
                ["ChapterList"] = "Список глав",
                ["InfoPanel"] = "Панель информации",
                ["Error"] = "Ошибка",
                ["Warning"] = "Предупреждение",
                ["Success"] = "Успех",
                ["ConfirmDelete"] = "Вы уверены, что хотите удалить эту главу?",
                ["FileFilter"] = "Файлы проектов SlovoV2 (*.slovoproj)|*.slovoproj|JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*",
                ["NoProject"] = "Нет открытого проекта",
                ["UnsavedChanges"] = "Несохраненные изменения",
                ["SaveChangesPrompt"] = "Сохранить изменения перед закрытием?",
                ["Yes"] = "Да",
                ["No"] = "Нет",
                ["Cancel"] = "Отмена",
                ["Close"] = "Закрыть",
                ["Notes"] = "Заметки",
                ["Status"] = "Статус",
                ["Search"] = "Поиск",
                ["Statistics"] = "Статистика",
                ["About"] = "О программе",
                ["Help"] = "Помощь",
                ["Settings"] = "Настройки",
                ["Edit"] = "Правка",
                ["File"] = "Файл",
                ["View"] = "Вид",
                ["Project"] = "Проект",
                ["EditProject"] = "Редактировать проект",
                ["EditProjectTitle"] = "Редактирование проекта",
                ["Save"] = "Сохранить",
                ["Characters"] = "Персонажи",
                ["AddCharacter"] = "Добавить персонажа",
                ["DeleteCharacter"] = "Удалить персонажа",
                ["CharacterName"] = "Имя персонажа",
                ["CharacterDescription"] = "Описание персонажа",
                ["CharacterNotes"] = "Заметки о персонаже",
                ["CharacterList"] = "Список персонажей",
                ["NoteList"] = "Список заметок",
                ["AddNote"] = "Добавить заметку",
                ["DeleteNote"] = "Удалить заметку",
                ["NoteTitle"] = "Заголовок заметки",
                ["NoteContent"] = "Содержание заметки",
                ["ConfirmDeleteCharacter"] = "Вы уверены, что хотите удалить этого персонажа?",
                ["ConfirmDeleteNote"] = "Вы уверены, что хотите удалить эту заметку?",
                ["DeleteChapterWithExport"] = "Экспортировать главу в .docx перед удалением?",
                ["ExportAndDelete"] = "Экспортировать и удалить",
                ["DeleteOnly"] = "Только удалить",
                ["Pictures"] = "Картинки",
                ["AddPicture"] = "Добавить картинку",
                ["DeletePicture"] = "Удалить картинку",
                ["PictureName"] = "Название картинки",
                ["PictureDescription"] = "Описание картинки",
                ["PictureFile"] = "Файл картинки",
                ["PictureViewer"] = "Просмотр картинки",
                ["SelectPictureFile"] = "Выберите файл изображения",
                ["PictureFileFilter"] = "Изображения (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|Все файлы (*.*)|*.*",
                ["ConfirmDeletePicture"] = "Вы уверены, что хотите удалить эту картинку?",
            },
            ["en-US"] = new Dictionary<string, string>
            {
                ["AppTitle"] = "SlovoV2 — Project Manager",
                ["NewProject"] = "New Project",
                ["OpenProject"] = "Open Project",
                ["SaveProject"] = "Save Project",
                ["SaveAs"] = "Save As...",
                ["Exit"] = "Exit",
                ["ProjectName"] = "Project Name",
                ["Author"] = "Author",
                ["Description"] = "Description",
                ["Language"] = "Language",
                ["CreatedAt"] = "Created At",
                ["ModifiedAt"] = "Modified At",
                ["Version"] = "Version",
                ["Chapters"] = "Chapters",
                ["AddChapter"] = "Add Chapter",
                ["DeleteChapter"] = "Delete Chapter",
                ["MoveUp"] = "Move Up",
                ["MoveDown"] = "Move Down",
                ["ChapterTitle"] = "Chapter Title",
                ["ChapterContent"] = "Chapter Content",
                ["ChapterStatus"] = "Status",
                ["Draft"] = "Draft",
                ["InProgress"] = "In Progress",
                ["Completed"] = "Completed",
                ["Archived"] = "Archived",
                ["WordCount"] = "Word Count",
                ["CharacterCount"] = "Character Count",
                ["TotalWordCount"] = "Total Words",
                ["TotalCharacterCount"] = "Total Characters",
                ["TotalCharsNoSpaces"] = "Chars without spaces",
                ["TotalAuthorSheets"] = "Author's sheets",
                ["AuthorSheetShort"] = "auth. sheet",
                ["ProjectInfo"] = "Project Info",
                ["ChapterEditor"] = "Chapter Editor",
                ["Toolbar"] = "Toolbar",
                ["ChapterList"] = "Chapter List",
                ["InfoPanel"] = "Info Panel",
                ["Error"] = "Error",
                ["Warning"] = "Warning",
                ["Success"] = "Success",
                ["ConfirmDelete"] = "Are you sure you want to delete this chapter?",
                ["FileFilter"] = "SlovoV2 Project Files (*.slovoproj)|*.slovoproj|JSON Files (*.json)|*.json|All Files (*.*)|*.*",
                ["NoProject"] = "No project open",
                ["UnsavedChanges"] = "Unsaved Changes",
                ["SaveChangesPrompt"] = "Do you want to save changes before closing?",
                ["Yes"] = "Yes",
                ["No"] = "No",
                ["Cancel"] = "Cancel",
                ["Close"] = "Close",
                ["Notes"] = "Notes",
                ["Status"] = "Status",
                ["Search"] = "Search",
                ["Statistics"] = "Statistics",
                ["About"] = "About",
                ["Help"] = "Help",
                ["Settings"] = "Settings",
                ["Edit"] = "Edit",
                ["File"] = "File",
                ["View"] = "View",
                ["Project"] = "Project",
                ["EditProject"] = "Edit Project",
                ["EditProjectTitle"] = "Edit Project",
                ["Save"] = "Save",
                ["Characters"] = "Characters",
                ["AddCharacter"] = "Add Character",
                ["DeleteCharacter"] = "Delete Character",
                ["CharacterName"] = "Character Name",
                ["CharacterDescription"] = "Character Description",
                ["CharacterNotes"] = "Character Notes",
                ["CharacterList"] = "Character List",
                ["NoteList"] = "Note List",
                ["AddNote"] = "Add Note",
                ["DeleteNote"] = "Delete Note",
                ["NoteTitle"] = "Note Title",
                ["NoteContent"] = "Note Content",
                ["ConfirmDeleteCharacter"] = "Are you sure you want to delete this character?",
                ["ConfirmDeleteNote"] = "Are you sure you want to delete this note?",
                ["DeleteChapterWithExport"] = "Export chapter to .docx before deleting?",
                ["ExportAndDelete"] = "Export and Delete",
                ["DeleteOnly"] = "Delete Only",
                ["Pictures"] = "Pictures",
                ["AddPicture"] = "Add Picture",
                ["DeletePicture"] = "Delete Picture",
                ["PictureName"] = "Picture Name",
                ["PictureDescription"] = "Picture Description",
                ["PictureFile"] = "Picture File",
                ["PictureViewer"] = "Picture Viewer",
                ["SelectPictureFile"] = "Select an image file",
                ["PictureFileFilter"] = "Images (*.png;*.jpg;*.jpeg;*.gif;*.bmp)|*.png;*.jpg;*.jpeg;*.gif;*.bmp|All Files (*.*)|*.*",
                ["ConfirmDeletePicture"] = "Are you sure you want to delete this picture?",
            }
        };

        private string _currentCulture = "ru-RU";

        /// <summary>
        /// Gets or sets the current culture code (e.g., "ru-RU" or "en-US").
        /// </summary>
        public string CurrentCulture
        {
            get => _currentCulture;
            set
            {
                if (_strings.ContainsKey(value))
                {
                    _currentCulture = value;
                    CultureChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Occurs when the current culture changes.
        /// </summary>
        public event EventHandler? CultureChanged;

        /// <summary>
        /// Gets the localized string for the specified key.
        /// </summary>
        public string this[string key]
        {
            get
            {
                if (_strings.TryGetValue(_currentCulture, out var cultureStrings) &&
                    cultureStrings.TryGetValue(key, out var value))
                {
                    return value;
                }
                return $"[{key}]";
            }
        }

        /// <summary>
        /// Gets a localized string by key.
        /// </summary>
        public string GetString(string key)
        {
            return this[key];
        }

        /// <summary>
        /// Gets the list of supported cultures.
        /// </summary>
        public static string[] SupportedCultures => ["ru-RU", "en-US"];

        /// <summary>
        /// Gets the display name for a culture code.
        /// </summary>
        public static string GetCultureDisplayName(string cultureCode)
        {
            return cultureCode switch
            {
                "ru-RU" => "Русский",
                "en-US" => "English",
                _ => cultureCode
            };
        }
    }
}