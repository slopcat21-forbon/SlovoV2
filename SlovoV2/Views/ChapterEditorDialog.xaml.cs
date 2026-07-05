using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Markup;
using System.Xml;
using Microsoft.Win32;
using SlovoV2.Controls;
using SlovoV2.Services;
using SlovoV2.ViewModels;

namespace SlovoV2.Views
{
    /// <summary>
    /// Interaction logic for ChapterEditorDialog.xaml
    /// </summary>
    public partial class ChapterEditorDialog : Window
    {
        private readonly ChapterViewModel _viewModel;
        private readonly Action? _onSave;
        private readonly string _language;
        private readonly SpellCheckService _spellCheckService;
        private bool _isUpdating;
        private bool _hasUnsavedChanges;
        private bool _isEditorLoaded;
        private bool _isResettingStyleCombo;
        private string _originalTitle = string.Empty;

        // System tray icon for minimize-to-tray functionality
        private System.Windows.Forms.NotifyIcon? _trayIcon;

        // Default style settings (loaded from saved defaults, or hardcoded fallbacks)
        private string _defaultFontFamily;
        private double _defaultFontSize;
        private double _defaultIndent;
        private double _defaultFirstLineIndent;
        private TextAlignment _defaultAlignment;
        private double _defaultLineSpacing;

        public ChapterEditorDialog(ChapterViewModel chapterViewModel, Action? onSave = null, string language = "ru-RU")
        {
            InitializeComponent();
            WindowStateService.Restore(this);

            // Load saved default style settings
            var saved = StyleSettings.LoadFromFile();
            _defaultFontFamily = saved.FontFamily;
            _defaultFontSize = saved.FontSize;
            _defaultIndent = saved.Indent;
            _defaultFirstLineIndent = saved.FirstLineIndent;
            _defaultAlignment = saved.GetAlignment();
            _defaultLineSpacing = saved.LineSpacing;

            _viewModel = chapterViewModel;
            _onSave = onSave;
            _language = language;
            _spellCheckService = new SpellCheckService();
            DataContext = chapterViewModel;
            _originalTitle = chapterViewModel.Title;
            Title = _originalTitle;

            Loaded += OnLoaded;
            ContentRichTextBox.TextChanged += OnTextChanged;
            StateChanged += OnWindowStateChanged;

            // Block the main window's Ctrl+S (SaveProjectCommand) from firing
            // while this dialog is open. We handle Ctrl+S ourselves.
            CommandBinding saveBinding = new CommandBinding(ApplicationCommands.Save,
                (_, e) => { SaveChapter(); e.Handled = true; },
                (_, e) => { e.CanExecute = true; e.Handled = true; });
            CommandBindings.Add(saveBinding);

            // Also catch Ctrl+S at the Window level as a fallback
            PreviewKeyDown += ChapterEditorDialog_PreviewKeyDown;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _isEditorLoaded = true;

            // Set document page padding from saved settings
            var docSettings = StyleSettings.LoadFromFile();
            ContentRichTextBox.Document.PagePadding = docSettings.GetPagePadding();
            ContentRichTextBox.Document.FontFamily = new FontFamily(_defaultFontFamily);
            ContentRichTextBox.Document.FontSize = _defaultFontSize;

            // Set the language for spell checking to match the project language
            try
            {
                ContentRichTextBox.Language = System.Windows.Markup.XmlLanguage.GetLanguage(_language);
            }
            catch
            {
                ContentRichTextBox.Language = System.Windows.Markup.XmlLanguage.GetLanguage("ru-RU");
            }

            // Initialize custom spell checking with Hunspell
            ContentRichTextBox.SetSpellCheckService(_spellCheckService);
            ContentRichTextBox.CurrentLanguage = _language;
            ContentRichTextBox.InitializeSpellCheck();

            // Check the current language menu item
            UpdateLanguageMenuCheck();

            // Load existing content into the RichTextBox
            if (!string.IsNullOrEmpty(_viewModel.Content))
            {
                // Check if content looks like XAML (starts with <FlowDocument or <Section)
                var trimmed = _viewModel.Content.TrimStart();
                if (trimmed.StartsWith("<FlowDocument", StringComparison.Ordinal) ||
                    trimmed.StartsWith("<Section", StringComparison.Ordinal))
                {
                    try
                    {
                        // Load XAML directly into the document using TextRange.Load
                        var xamlBytes = System.Text.Encoding.UTF8.GetBytes(_viewModel.Content);
                        using var stream = new MemoryStream(xamlBytes);
                        var range = new TextRange(
                            ContentRichTextBox.Document.ContentStart,
                            ContentRichTextBox.Document.ContentEnd);
                        range.Load(stream, DataFormats.Xaml);
                        ContentRichTextBox.Document.FontFamily = new FontFamily("Georgia");
                        ContentRichTextBox.Document.FontSize = 14;
                        
                        // Run spell check after loading content
                        Dispatcher.BeginInvoke(new Action(() =>
                        {
                            ContentRichTextBox.RunSpellCheck();
                        }), System.Windows.Threading.DispatcherPriority.Background);
                        return;
                    }
                    catch
                    {
                        // Fall through to plain text fallback
                    }
                }

                // Fallback: treat as plain text
                var paragraph = new Paragraph();
                paragraph.Margin = new Thickness(0);
                paragraph.Padding = new Thickness(0);
                paragraph.FontFamily = new FontFamily("Georgia");
                paragraph.FontSize = 14;
                paragraph.Inlines.Add(new Run(_viewModel.Content));
                ContentRichTextBox.Document.Blocks.Clear();
                ContentRichTextBox.Document.Blocks.Add(paragraph);
            }

            // Run spell check after loading content (for empty or fallback content)
            Dispatcher.BeginInvoke(new Action(() =>
            {
                ContentRichTextBox.RunSpellCheck();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating) return;
            _isUpdating = true;

            // Remove any auto-created lists (numbered or bulleted)
            RemoveAutoLists();

            // Mark as having unsaved changes
            MarkUnsaved();

            _isUpdating = false;
        }

        /// <summary>
        /// Handles text changes in the chapter title TextBox to track unsaved changes.
        /// </summary>
        private void TitleTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isUpdating) return;
            MarkUnsaved();
        }

        /// <summary>
        /// Removes any List elements that WPF RichTextBox auto-creates for numbered/bulleted lists.
        /// Also resets paragraph indentation/margins to prevent list-like appearance.
        /// </summary>
        private void RemoveAutoLists()
        {
            var document = ContentRichTextBox.Document;
            bool changed = false;

            // Collect lists to remove (iterate backwards to avoid modification issues)
            var listsToRemove = new List<System.Windows.Documents.List>();
            foreach (var block in document.Blocks)
            {
                if (block is System.Windows.Documents.List list)
                {
                    listsToRemove.Add(list);
                }
            }

            foreach (var list in listsToRemove)
            {
                // Convert list items to plain paragraphs
                var items = new List<Paragraph>();
                foreach (var listItem in list.ListItems)
                {
                    foreach (var childBlock in listItem.Blocks)
                    {
                        if (childBlock is Paragraph p)
                        {
                            p.Margin = new Thickness(0);
                            p.Padding = new Thickness(0);
                            p.TextIndent = 0;
                            items.Add(p);
                        }
                    }
                }

                // Replace the list with its paragraphs
                var afterList = list.NextBlock;
                document.Blocks.Remove(list);
                for (int i = items.Count - 1; i >= 0; i--)
                {
                    if (afterList != null)
                        document.Blocks.InsertAfter(afterList, items[i]);
                    else
                        document.Blocks.Add(items[i]);
                }
                changed = true;
            }

            if (changed)
            {
                // Re-apply default font
                document.FontFamily = new FontFamily("Georgia");
                document.FontSize = 14;
            }

            // Reset paragraphs that might have inherited list-like indentation from WPF's
            // auto-formatting. Only target paragraphs with small left margins (<= 50px)
            // that are characteristic of auto-created list indentation.
            // We detect "list-like" paragraphs by checking for small left margin combined
            // with Normal font weight (auto-list paragraphs don't carry Bold/Italic style).
            foreach (var block in document.Blocks)
            {
                if (block is Paragraph p)
                {
                    // Skip paragraphs that have intentional style formatting:
                    // - Bold font weight (Heading style)
                    // - Italic font style (Epigraph style)
                    // - Center alignment (Heading style)
                    // - Right alignment combined with italic (Epigraph style)
                    bool isStyled = p.FontWeight == FontWeights.Bold ||
                                    (p.FontStyle == FontStyles.Italic && p.TextAlignment == TextAlignment.Right) ||
                                    p.TextAlignment == TextAlignment.Center;

                    if (isStyled)
                        continue;

                    // Only reset small list-like indentation (WPF auto-applies ~20-40px)
                    if (p.Margin.Left > 0 && p.Margin.Left <= 50)
                    {
                        p.Margin = new Thickness(0);
                        changed = true;
                    }
                    if (p.TextIndent != 0)
                    {
                        p.TextIndent = 0;
                        changed = true;
                    }
                    if (p.Padding.Left != 0 || p.Padding.Top != 0 ||
                        p.Padding.Right != 0 || p.Padding.Bottom != 0)
                    {
                        p.Padding = new Thickness(0);
                        changed = true;
                    }
                }
            }
        }

        /// <summary>
        /// Window-level PreviewKeyDown to catch Ctrl+S even when focus is on toolbar or title.
        /// </summary>
        private void ChapterEditorDialog_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.S)
            {
                SaveChapter();
                e.Handled = true;
            }
        }

        private void ContentRichTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Handle keyboard shortcuts
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                switch (e.Key)
                {
                    case Key.B:
                        ToggleBold();
                        e.Handled = true;
                        break;
                    case Key.I:
                        ToggleItalic();
                        e.Handled = true;
                        break;
                    case Key.U:
                        ToggleUnderline();
                        e.Handled = true;
                        break;
                    case Key.S:
                        SaveChapter();
                        e.Handled = true;
                        break;
                }
            }

            // Ctrl+- => En Dash (среднее тире)
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.OemMinus)
            {
                InsertText("–");
                e.Handled = true;
            }

            // Ctrl+Shift+- => Em Dash (длинное тире)
            if (Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift) && e.Key == Key.OemMinus)
            {
                InsertText("—");
                e.Handled = true;
            }

            // Enter => prevent auto-indent and auto-list on the new paragraph
            // WPF auto-applies TextIndent when Enter creates a new paragraph,
            // and also auto-converts dash-prefixed lines into List items.
            // We use Dispatcher.BeginInvoke at Input priority so the new paragraph
            // exists by the time we reset its properties.
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.None)
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    var caretPosition = ContentRichTextBox.CaretPosition;
                    var paragraph = caretPosition.Paragraph;
                    if (paragraph != null)
                    {
                        // Reset any auto-applied TextIndent
                        if (paragraph.TextIndent != 0)
                        {
                            paragraph.TextIndent = 0;
                        }
                        // Reset any auto-applied Margin (list items get increased left margin)
                        if (paragraph.Margin.Left > 0 || paragraph.Margin.Top > 0 ||
                            paragraph.Margin.Right > 0 || paragraph.Margin.Bottom > 0)
                        {
                            paragraph.Margin = new Thickness(0);
                        }
                        // Reset any auto-applied Padding
                        if (paragraph.Padding.Left > 0 || paragraph.Padding.Top > 0 ||
                            paragraph.Padding.Right > 0 || paragraph.Padding.Bottom > 0)
                        {
                            paragraph.Padding = new Thickness(0);
                        }
                    }
                    // Also clean up any List elements that WPF may have created
                    RemoveAutoLists();
                }), System.Windows.Threading.DispatcherPriority.Input);
            }

            // Tab => always insert a plain tab character and prevent WPF's built-in
            // list auto-formatting. WPF RichTextBox auto-converts lines starting with
            // dash/minus into ListItem elements when Tab is pressed, creating unwanted
            // increased indentation. We intercept ALL Tab presses to prevent this.
            if (e.Key == Key.Tab && Keyboard.Modifiers == ModifierKeys.None)
            {
                // Prevent WPF from processing Tab (which would create a list or move focus)
                e.Handled = true;

                // Insert a standard tab character at the caret position
                var caretPosition = ContentRichTextBox.CaretPosition;
                caretPosition.InsertTextInRun("\t");

                // Also clean up any List elements that may have been created
                Dispatcher.BeginInvoke(new Action(RemoveAutoLists),
                    System.Windows.Threading.DispatcherPriority.Input);
            }
        }

        #region Formatting Helpers

        private void ToggleBold()
        {
            var selection = ContentRichTextBox.Selection;
            if (selection.IsEmpty) return;

            var currentWeight = selection.GetPropertyValue(TextElement.FontWeightProperty);
            selection.ApplyPropertyValue(TextElement.FontWeightProperty,
                currentWeight != null && currentWeight.Equals(FontWeights.Bold)
                    ? FontWeights.Normal
                    : FontWeights.Bold);
        }

        private void ToggleItalic()
        {
            var selection = ContentRichTextBox.Selection;
            if (selection.IsEmpty) return;

            var currentStyle = selection.GetPropertyValue(TextElement.FontStyleProperty);
            selection.ApplyPropertyValue(TextElement.FontStyleProperty,
                currentStyle != null && currentStyle.Equals(FontStyles.Italic)
                    ? FontStyles.Normal
                    : FontStyles.Italic);
        }

        private void ToggleUnderline()
        {
            var selection = ContentRichTextBox.Selection;
            if (selection.IsEmpty) return;

            var currentDecorations = selection.GetPropertyValue(Inline.TextDecorationsProperty);
            if (currentDecorations != null && currentDecorations.Equals(TextDecorations.Underline))
            {
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
            else
            {
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
            }
        }

        private void SetAlignment(TextAlignment alignment)
        {
            var selection = ContentRichTextBox.Selection;
            Paragraph? paragraph;

            if (selection.IsEmpty)
            {
                // Apply to current paragraph
                paragraph = selection.Start.Paragraph;
            }
            else
            {
                paragraph = selection.Start.Paragraph;
            }

            if (paragraph != null)
            {
                paragraph.TextAlignment = alignment;
            }
        }

        /// <summary>
        /// Inserts text at the current caret position, replacing any selection.
        /// </summary>
        private void InsertText(string text)
        {
            var selection = ContentRichTextBox.Selection;
            if (!selection.IsEmpty)
            {
                // Replace selected text
                selection.Text = text;
            }
            else
            {
                // Insert at caret position
                var caretPosition = ContentRichTextBox.CaretPosition;
                caretPosition.InsertTextInRun(text);
                // Move caret after the inserted text
                var nextPosition = caretPosition.GetPositionAtOffset(text.Length);
                if (nextPosition != null)
                {
                    ContentRichTextBox.CaretPosition = nextPosition;
                }
            }
            ContentRichTextBox.Focus();
        }

        #endregion

        #region Minimize to System Tray

        /// <summary>
        /// Handles the "Свернуть в трей" menu item click.
        /// Minimizes the window to the system tray instead of hiding it completely.
        /// </summary>
        private void MinimizeToTray_Click(object sender, RoutedEventArgs e)
        {
            MinimizeToTray();
        }

        /// <summary>
        /// Intercepts window minimization (via the title bar button) and
        /// redirects it to the system tray instead of the taskbar.
        /// </summary>
        private void OnWindowStateChanged(object? sender, EventArgs e)
        {
            if (WindowState == WindowState.Minimized)
            {
                // Immediately restore the state to Normal so that when the user
                // restores from tray, the window doesn't re-minimize.
                WindowState = WindowState.Normal;
                MinimizeToTray();
            }
        }

        /// <summary>
        /// Minimizes the editor window to the system tray.
        /// Creates the tray icon on first use.
        /// </summary>
        private void MinimizeToTray()
        {
            if (_trayIcon == null)
                CreateTrayIcon();

            // Hide the window instead of closing it
            Hide();
        }

        /// <summary>
        /// Creates the system tray NotifyIcon with a context menu for restore/close.
        /// Uses fully qualified WinForms types to avoid namespace conflicts with WPF.
        /// </summary>
        private void CreateTrayIcon()
        {
            _trayIcon = new System.Windows.Forms.NotifyIcon();

            // Try to extract the application icon for the tray; fall back to a default icon
            try
            {
                var appPath = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
                if (appPath != null)
                    _trayIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(appPath);
            }
            catch
            {
                // If we can't get the app icon, the tray icon will have no visible icon
                // (the context menu will still work)
            }

            _trayIcon.Text = string.IsNullOrEmpty(_originalTitle)
                ? "Редактор главы"
                : _originalTitle;

            _trayIcon.Visible = true;

            // Double-click on the tray icon restores the window
            _trayIcon.DoubleClick += (_, _) => RestoreFromTray();

            // Create a context menu for the tray icon
            var contextMenu = new System.Windows.Forms.ContextMenuStrip();
            contextMenu.Items.Add("Открыть", null, (_, _) => RestoreFromTray());
            contextMenu.Items.Add("Закрыть", null, (_, _) => CloseFromTray());
            _trayIcon.ContextMenuStrip = contextMenu;
        }

        /// <summary>
        /// Restores the editor window from the system tray.
        /// </summary>
        private void RestoreFromTray()
        {
            Show();
            WindowState = WindowState.Normal;
            Activate();
            Focus();
        }

        /// <summary>
        /// Closes the editor window from the system tray context menu.
        /// The normal OnClosing logic (save prompt) will still apply.
        /// </summary>
        private void CloseFromTray()
        {
            Show(); // Show the window briefly so OnClosing can prompt the user if needed
            Close();
        }

        /// <summary>
        /// Cleans up the tray icon resources.
        /// </summary>
        private void DisposeTrayIcon()
        {
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
        }

        #endregion

        #region Save / Unsaved Changes

        /// <summary>
        /// Marks the document as having unsaved changes and updates the title bar.
        /// </summary>
        private void MarkUnsaved()
        {
            if (_hasUnsavedChanges) return;
            _hasUnsavedChanges = true;
            Title = _originalTitle + " *";
        }

        /// <summary>
        /// Clears the unsaved changes indicator from the title bar.
        /// </summary>
        private void ClearUnsavedFlag()
        {
            _hasUnsavedChanges = false;
            Title = _originalTitle;
        }

        private void SaveChapter()
        {
            // Clear spell check highlights before saving to avoid persisting them in XAML
            ContentRichTextBox.ClearSpellCheckHighlights();

            // Flush any pending text changes to the ViewModel (serialize as XAML)
            using var stream = new MemoryStream();
            var range = new TextRange(
                ContentRichTextBox.Document.ContentStart,
                ContentRichTextBox.Document.ContentEnd);
            range.Save(stream, DataFormats.Xaml);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            _viewModel.Content = reader.ReadToEnd();

            // Re-run spell check after saving
            if (ContentRichTextBox.IsCustomSpellCheckEnabled)
                ContentRichTextBox.RunSpellCheck();

            // Invoke the save callback (saves project to disk)
            _onSave?.Invoke();

            // Update the original title to reflect any title changes
            _originalTitle = _viewModel.Title;

            // Clear the unsaved changes indicator
            ClearUnsavedFlag();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            SaveChapter();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // Save window position and size
            WindowStateService.Save(this);

            // Clean up spell check resources
            ContentRichTextBox.Cleanup();
            _spellCheckService.Dispose();

            if (_hasUnsavedChanges)
            {
                var result = MessageBox.Show(
                    "В главе есть несохранённые изменения. Сохранить перед закрытием?",
                    "Несохранённые изменения",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning);

                switch (result)
                {
                    case MessageBoxResult.Yes:
                        SaveChapter();
                        break;
                    case MessageBoxResult.No:
                        // Close without saving
                        break;
                    case MessageBoxResult.Cancel:
                        e.Cancel = true;
                        return;
                }
            }

            // Clean up the system tray icon
            DisposeTrayIcon();

            base.OnClosing(e);
        }

        #endregion

        #region Toolbar Button Handlers

        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleBold();
        }

        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleItalic();
        }

        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleUnderline();
        }

        private void AlignLeftButton_Click(object sender, RoutedEventArgs e)
        {
            SetAlignment(TextAlignment.Left);
        }

        private void AlignCenterButton_Click(object sender, RoutedEventArgs e)
        {
            SetAlignment(TextAlignment.Center);
        }

        private void AlignRightButton_Click(object sender, RoutedEventArgs e)
        {
            SetAlignment(TextAlignment.Right);
        }

        private void AlignJustifyButton_Click(object sender, RoutedEventArgs e)
        {
            SetAlignment(TextAlignment.Justify);
        }

        private void EmDashButton_Click(object sender, RoutedEventArgs e)
        {
            InsertText("—");
        }

        private void EnDashButton_Click(object sender, RoutedEventArgs e)
        {
            InsertText("–");
        }

        private void LeftGuillemetButton_Click(object sender, RoutedEventArgs e)
        {
            InsertText("«");
        }

        private void RightGuillemetButton_Click(object sender, RoutedEventArgs e)
        {
            InsertText("»");
        }

        private void FontFamilyCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontFamilyCombo.SelectedItem == null) return;

            string? fontName = null;
            if (FontFamilyCombo.SelectedItem is ComboBoxItem item)
            {
                fontName = item.Content?.ToString();
            }
            else
            {
                fontName = FontFamilyCombo.SelectedItem?.ToString();
            }

            if (string.IsNullOrEmpty(fontName)) return;

            var selection = ContentRichTextBox.Selection;
            if (selection.IsEmpty) return;

            selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(fontName));
        }

        private void FontSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontSizeCombo.SelectedItem == null) return;

            string? sizeText = null;
            if (FontSizeCombo.SelectedItem is ComboBoxItem item)
            {
                sizeText = item.Content?.ToString();
            }
            else
            {
                sizeText = FontSizeCombo.SelectedItem?.ToString();
            }

            if (string.IsNullOrEmpty(sizeText) || !double.TryParse(sizeText, out double fontSize)) return;

            var selection = ContentRichTextBox.Selection;
            if (selection.IsEmpty) return;

            selection.ApplyPropertyValue(TextElement.FontSizeProperty, fontSize);
        }

        private void ImportDocxButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Word Documents (*.docx)|*.docx",
                Title = "Импорт из .docx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _isUpdating = true;
                    DocxService.ImportFromDocx(dialog.FileName, ContentRichTextBox.Document);
                    // Save the imported content as XAML to preserve formatting
                    using var stream = new MemoryStream();
                    var range = new TextRange(
                        ContentRichTextBox.Document.ContentStart,
                        ContentRichTextBox.Document.ContentEnd);
                    range.Save(stream, DataFormats.Xaml);
                    stream.Position = 0;
                    using var reader = new StreamReader(stream);
                    _viewModel.Content = reader.ReadToEnd();
                    _isUpdating = false;
                    MarkUnsaved();
                }
                catch (Exception ex)
                {
                    _isUpdating = false;
                    MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка импорта",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ExportDocxButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Word Documents (*.docx)|*.docx",
                Title = "Экспорт в .docx",
                FileName = $"{_viewModel.Title}.docx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    DocxService.ExportToDocx(ContentRichTextBox.Document, dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка экспорта",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DocumentSettings_Click(object sender, RoutedEventArgs e)
        {
            var currentPadding = ContentRichTextBox.Document.PagePadding;
            var dialog = new DocumentSettingsDialog(currentPadding);

            if (dialog.ShowDialog() == true)
            {
                ContentRichTextBox.Document.PagePadding = dialog.SelectedPagePadding;
                MarkUnsaved();
            }
        }

        private void StyleSettings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new StyleSettingsDialog(
                _defaultFontFamily, _defaultFontSize,
                _defaultIndent, _defaultFirstLineIndent,
                _defaultAlignment, _defaultLineSpacing);

            if (dialog.ShowDialog() == true)
            {
                _defaultFontFamily = dialog.SelectedFontFamily;
                _defaultFontSize = dialog.SelectedFontSize;
                _defaultIndent = dialog.SelectedIndent;
                _defaultFirstLineIndent = dialog.SelectedFirstLineIndent;
                _defaultAlignment = dialog.SelectedAlignment;
                _defaultLineSpacing = dialog.SelectedLineSpacing;

                // Apply the new default style to the entire document
                ApplyDefaultStyleToDocument();
            }
        }

        /// <summary>
        /// Applies the configured default style to the entire document.
        /// Preserves paragraphs that have Heading or Epigraph style applied.
        /// Uses StyleSettings for accurate style detection.
        /// </summary>
        private void ApplyDefaultStyleToDocument()
        {
            var document = ContentRichTextBox.Document;
            document.FontFamily = new FontFamily(_defaultFontFamily);
            document.FontSize = _defaultFontSize;

            var settings = StyleSettings.LoadFromFile();

            // Apply to all existing paragraphs, preserving Heading and Epigraph styles
            foreach (var block in document.Blocks)
            {
                if (block is Paragraph p)
                {
                    // Detect if this paragraph has Heading or Epigraph style applied
                    // by comparing against the configured style settings
                    bool isHeading = IsHeadingStyle(p, settings);
                    bool isEpigraph = IsEpigraphStyle(p, settings);

                    if (isHeading || isEpigraph)
                        continue;

                    p.FontFamily = new FontFamily(_defaultFontFamily);
                    p.FontSize = _defaultFontSize;
                    p.FontWeight = FontWeights.Normal;
                    p.FontStyle = FontStyles.Normal;
                    p.TextAlignment = _defaultAlignment;
                    p.LineHeight = _defaultFontSize * _defaultLineSpacing;
                    p.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                    p.Margin = new Thickness(_defaultIndent, 0, 0, 0);
                    p.TextIndent = _defaultFirstLineIndent;
                    p.Padding = new Thickness(0);
                }
            }
        }

        /// <summary>
        /// Determines if a paragraph has the Heading style applied by comparing
        /// its formatting against the configured Heading style settings.
        /// </summary>
        private static bool IsHeadingStyle(Paragraph p, StyleSettings settings)
        {
            // Heading: Bold + Center alignment (default configuration)
            bool isBold = p.FontWeight == FontWeights.Bold;
            bool isCenterAligned = p.TextAlignment == settings.GetAlignment(settings.HeadingAlignment);
            bool correctFontSize = Math.Abs(p.FontSize - settings.HeadingFontSize) < 0.5;

            return isBold && isCenterAligned && correctFontSize;
        }

        /// <summary>
        /// Determines if a paragraph has the Epigraph style applied by comparing
        /// its formatting against the configured Epigraph style settings.
        /// </summary>
        private static bool IsEpigraphStyle(Paragraph p, StyleSettings settings)
        {
            // Epigraph: Italic + Right alignment or large left margin
            bool isItalic = p.FontStyle == FontStyles.Italic;
            bool isRightAligned = p.TextAlignment == settings.GetAlignment(settings.EpigraphAlignment);
            bool hasLeftMargin = p.Margin.Left >= settings.EpigraphIndent - 10;
            bool correctFontSize = Math.Abs(p.FontSize - settings.EpigraphFontSize) < 0.5;

            return isItalic && (isRightAligned || hasLeftMargin) && correctFontSize;
        }

        private void ApplyDefaultStyle_Click(object sender, RoutedEventArgs e)
        {
            var selection = ContentRichTextBox.Selection;
            if (selection.IsEmpty) return;

            // Apply configured default style to selection
            selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(_defaultFontFamily));
            selection.ApplyPropertyValue(TextElement.FontSizeProperty, _defaultFontSize);
            selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
            selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
            selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);

            // Apply paragraph-level settings if a paragraph is selected
            var paragraph = selection.Start.Paragraph;
            if (paragraph != null)
            {
                paragraph.TextAlignment = _defaultAlignment;
                paragraph.LineHeight = _defaultFontSize * _defaultLineSpacing;
                paragraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                paragraph.Margin = new Thickness(_defaultIndent, 0, 0, 0);
                paragraph.TextIndent = _defaultFirstLineIndent;
                paragraph.Padding = new Thickness(0);
            }
        }

        private void ClearFormatting_Click(object sender, RoutedEventArgs e)
        {
            var selection = ContentRichTextBox.Selection;

            if (selection.IsEmpty)
            {
                // No selection: clear formatting from the ENTIRE document
                var document = ContentRichTextBox.Document;
                document.FontFamily = new FontFamily(_defaultFontFamily);
                document.FontSize = _defaultFontSize;

                foreach (var block in document.Blocks)
                {
                    if (block is Paragraph p)
                    {
                        p.FontFamily = new FontFamily(_defaultFontFamily);
                        p.FontSize = _defaultFontSize;
                        p.FontWeight = FontWeights.Normal;
                        p.FontStyle = FontStyles.Normal;
                        p.TextAlignment = _defaultAlignment;
                        p.LineHeight = _defaultFontSize * _defaultLineSpacing;
                        p.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                        p.Margin = new Thickness(_defaultIndent, 0, 0, 0);
                        p.TextIndent = _defaultFirstLineIndent;
                        p.Padding = new Thickness(0);

                        // Clear run-level formatting in all inlines
                        foreach (var inline in p.Inlines)
                        {
                            if (inline is Run run)
                            {
                                run.FontFamily = new FontFamily(_defaultFontFamily);
                                run.FontSize = _defaultFontSize;
                                run.FontWeight = FontWeights.Normal;
                                run.FontStyle = FontStyles.Normal;
                                run.TextDecorations = null;
                            }
                        }
                    }
                }
            }
            else
            {
                // Reset formatting on selection to document defaults (configured style)
                // Do NOT touch Foreground/Background as null values can make text invisible
                selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(_defaultFontFamily));
                selection.ApplyPropertyValue(TextElement.FontSizeProperty, _defaultFontSize);
                selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);

                // Apply paragraph-level settings to all paragraphs in selection
                var paragraphs = GetSelectedParagraphs(selection);
                foreach (var paragraph in paragraphs)
                {
                    paragraph.TextAlignment = _defaultAlignment;
                    paragraph.LineHeight = _defaultFontSize * _defaultLineSpacing;
                    paragraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                    paragraph.Margin = new Thickness(_defaultIndent, 0, 0, 0);
                    paragraph.TextIndent = _defaultFirstLineIndent;
                    paragraph.Padding = new Thickness(0);
                }
            }
        }

        #region Style Application (Heading, Epigraph, Normal)

        /// <summary>
        /// Handles the style selector combo box on the toolbar.
        /// Applies the selected style to the current selection or paragraph.
        /// </summary>
        private void StyleSelectorCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StyleSelectorCombo.SelectedIndex < 0) return;

            // Guard against the event firing during XAML initialization
            // before ContentRichTextBox is ready (SelectedIndex=0 in XAML triggers this)
            if (!_isEditorLoaded) return;

            // Guard against re-entrant call when we reset SelectedIndex to 0 below
            if (_isResettingStyleCombo) return;

            switch (StyleSelectorCombo.SelectedIndex)
            {
                case 1:
                    ApplyHeadingStyle();
                    break;
                case 2:
                    ApplyEpigraphStyle();
                    break;
                default:
                    ApplyNormalStyle();
                    break;
            }

            // Reset the combo back to "Основной" after applying
            // so the user can re-apply the same style without re-selecting.
            // Use a flag to prevent re-entrant SelectionChanged from overwriting the style.
            _isResettingStyleCombo = true;
            StyleSelectorCombo.SelectedIndex = 0;
            _isResettingStyleCombo = false;
        }

        /// <summary>
        /// Applies the "Заголовок" style to the current selection or paragraph.
        /// Uses settings from StyleSettings (loaded from file or defaults).
        /// When multiple paragraphs are selected, applies to all of them.
        /// </summary>
        private void ApplyHeadingStyle()
        {
            var settings = StyleSettings.LoadFromFile();
            var selection = ContentRichTextBox.Selection;

            // Get all paragraphs in the selection (or current paragraph if empty selection)
            var paragraphs = GetSelectedParagraphs(selection);
            if (paragraphs.Count == 0) return;

            foreach (var paragraph in paragraphs)
            {
                paragraph.FontFamily = new FontFamily(settings.HeadingFontFamily);
                paragraph.FontSize = settings.HeadingFontSize;
                paragraph.FontWeight = settings.GetFontWeight(settings.HeadingFontWeight);
                paragraph.FontStyle = FontStyles.Normal;
                paragraph.TextAlignment = settings.GetAlignment(settings.HeadingAlignment);
                paragraph.LineHeight = settings.HeadingFontSize * settings.HeadingLineSpacing;
                paragraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                paragraph.Margin = new Thickness(settings.HeadingIndent, 0, 0, 0);
                paragraph.TextIndent = settings.HeadingFirstLineIndent;
                paragraph.Padding = new Thickness(0);

                // Clear run-level formatting in all inlines so paragraph style takes effect
                foreach (var inline in paragraph.Inlines)
                {
                    if (inline is Run run)
                    {
                        run.FontFamily = new FontFamily(settings.HeadingFontFamily);
                        run.FontSize = settings.HeadingFontSize;
                        run.FontWeight = settings.GetFontWeight(settings.HeadingFontWeight);
                        run.FontStyle = FontStyles.Normal;
                        run.TextDecorations = null;
                    }
                }
            }

            // Also apply run-level properties if there's a selection
            if (!selection.IsEmpty)
            {
                selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(settings.HeadingFontFamily));
                selection.ApplyPropertyValue(TextElement.FontSizeProperty, settings.HeadingFontSize);
                selection.ApplyPropertyValue(TextElement.FontWeightProperty, settings.GetFontWeight(settings.HeadingFontWeight));
                selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
        }

        /// <summary>
        /// Applies the "Эпиграф" style to the current selection or paragraph.
        /// Uses settings from StyleSettings (loaded from file or defaults).
        /// When multiple paragraphs are selected, applies to all of them.
        /// </summary>
        private void ApplyEpigraphStyle()
        {
            var settings = StyleSettings.LoadFromFile();
            var selection = ContentRichTextBox.Selection;

            // Get all paragraphs in the selection (or current paragraph if empty selection)
            var paragraphs = GetSelectedParagraphs(selection);
            if (paragraphs.Count == 0) return;

            foreach (var paragraph in paragraphs)
            {
                paragraph.FontFamily = new FontFamily(settings.EpigraphFontFamily);
                paragraph.FontSize = settings.EpigraphFontSize;
                paragraph.FontWeight = FontWeights.Normal;
                paragraph.FontStyle = settings.GetFontStyle(settings.EpigraphFontStyle);
                paragraph.TextAlignment = settings.GetAlignment(settings.EpigraphAlignment);
                paragraph.LineHeight = settings.EpigraphFontSize * settings.EpigraphLineSpacing;
                paragraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                paragraph.Margin = new Thickness(settings.EpigraphIndent, 0, 0, 0);
                paragraph.TextIndent = settings.EpigraphFirstLineIndent;
                paragraph.Padding = new Thickness(0);

                // Clear run-level formatting in all inlines so paragraph style takes effect
                foreach (var inline in paragraph.Inlines)
                {
                    if (inline is Run run)
                    {
                        run.FontFamily = new FontFamily(settings.EpigraphFontFamily);
                        run.FontSize = settings.EpigraphFontSize;
                        run.FontWeight = FontWeights.Normal;
                        run.FontStyle = settings.GetFontStyle(settings.EpigraphFontStyle);
                        run.TextDecorations = null;
                    }
                }
            }

            // Also apply run-level properties if there's a selection
            if (!selection.IsEmpty)
            {
                selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(settings.EpigraphFontFamily));
                selection.ApplyPropertyValue(TextElement.FontSizeProperty, settings.EpigraphFontSize);
                selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                selection.ApplyPropertyValue(TextElement.FontStyleProperty, settings.GetFontStyle(settings.EpigraphFontStyle));
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
        }

        /// <summary>
        /// Applies the "Основной" (Normal) style to the current selection or paragraph.
        /// When multiple paragraphs are selected, applies to all of them.
        /// </summary>
        private void ApplyNormalStyle()
        {
            var settings = StyleSettings.LoadFromFile();
            var selection = ContentRichTextBox.Selection;

            // Get all paragraphs in the selection (or current paragraph if empty selection)
            var paragraphs = GetSelectedParagraphs(selection);
            if (paragraphs.Count == 0) return;

            foreach (var paragraph in paragraphs)
            {
                paragraph.FontFamily = new FontFamily(settings.FontFamily);
                paragraph.FontSize = settings.FontSize;
                paragraph.FontWeight = FontWeights.Normal;
                paragraph.FontStyle = FontStyles.Normal;
                paragraph.TextAlignment = settings.GetAlignment();
                paragraph.LineHeight = settings.FontSize * settings.LineSpacing;
                paragraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                paragraph.Margin = new Thickness(settings.Indent, 0, 0, 0);
                paragraph.TextIndent = settings.FirstLineIndent;
                paragraph.Padding = new Thickness(0);

                // Clear run-level formatting in all inlines so paragraph style takes effect
                foreach (var inline in paragraph.Inlines)
                {
                    if (inline is Run run)
                    {
                        run.FontFamily = new FontFamily(settings.FontFamily);
                        run.FontSize = settings.FontSize;
                        run.FontWeight = FontWeights.Normal;
                        run.FontStyle = FontStyles.Normal;
                        run.TextDecorations = null;
                    }
                }
            }

            // Also apply run-level properties if there's a selection
            if (!selection.IsEmpty)
            {
                selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(settings.FontFamily));
                selection.ApplyPropertyValue(TextElement.FontSizeProperty, settings.FontSize);
                selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
        }

        /// <summary>
        /// Gets all unique paragraphs covered by the current selection.
        /// If the selection is empty, returns the current paragraph (where the caret is).
        /// </summary>
        private List<Paragraph> GetSelectedParagraphs(TextSelection selection)
        {
            var paragraphs = new List<Paragraph>();

            if (selection.IsEmpty)
            {
                // Return the current paragraph only
                var p = ContentRichTextBox.CaretPosition.Paragraph;
                if (p != null)
                    paragraphs.Add(p);
                return paragraphs;
            }

            // Iterate through all paragraphs from start to end of selection
            var start = selection.Start;
            var end = selection.End;

            // Ensure we traverse in the correct direction
            if (start.CompareTo(end) > 0)
            {
                var temp = start;
                start = end;
                end = temp;
            }

            var navigator = start;
            while (navigator != null && navigator.CompareTo(end) <= 0)
            {
                var paragraph = navigator.Paragraph;
                if (paragraph != null && !paragraphs.Contains(paragraph))
                {
                    paragraphs.Add(paragraph);
                }

                // Move to the next content position
                var next = navigator.GetNextContextPosition(LogicalDirection.Forward);
                if (next == null || next.CompareTo(navigator) == 0)
                    break;
                navigator = next;
            }

            return paragraphs;
        }

        #endregion

        /// <summary>
        /// Applies the selected language to the selected text (or the whole document if nothing is selected).
        /// </summary>
        private void SetLanguage_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is string cultureCode)
            {
                // Update the check marks
                UpdateLanguageMenuCheck(cultureCode);

                // Apply language to selection, or whole document if nothing selected
                var selection = ContentRichTextBox.Selection;
                if (!selection.IsEmpty)
                {
                    // Apply to selected text only
                    selection.ApplyPropertyValue(
                        FrameworkElement.LanguageProperty,
                        System.Windows.Markup.XmlLanguage.GetLanguage(cultureCode));
                }
                else
                {
                    // Apply to the entire document
                    ContentRichTextBox.Language = System.Windows.Markup.XmlLanguage.GetLanguage(cultureCode);
                }

                // Update spell check language
                ContentRichTextBox.CurrentLanguage = cultureCode;
            }
        }

        /// <summary>
        /// Toggles the custom spell check on/off.
        /// </summary>
        private void SpellCheckMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem)
            {
                ContentRichTextBox.IsCustomSpellCheckEnabled = menuItem.IsChecked;
            }
        }

        /// <summary>
        /// Updates the check state on the Language menu items.
        /// </summary>
        private void UpdateLanguageMenuCheck(string? activeCulture = null)
        {
            activeCulture ??= _language;

            foreach (MenuItem langItem in LanguageMenu.Items)
            {
                langItem.IsChecked = langItem.Tag is string tag && tag == activeCulture;
            }
        }

        #endregion
    }
}