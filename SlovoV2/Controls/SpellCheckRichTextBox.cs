using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SlovoV2.Services;

namespace SlovoV2.Controls
{
    public class SpellCheckRichTextBox : RichTextBox
    {
        private SpellCheckService? _spellCheckService;
        private DispatcherTimer? _spellCheckTimer;
        private bool _isSpellCheckEnabled = true;
        private string _currentLanguage = "ru-RU";
        private bool _isRunningSpellCheck;
        private SpellCheckAdorner? _adorner;

        /// <summary>
        /// Indicates whether a spell check operation is currently in progress.
        /// Used by external code (e.g., ChapterEditorDialog) to avoid reacting
        /// to TextChanged events caused by spell check document modifications.
        /// </summary>
        public bool IsRunningSpellCheck => _isRunningSpellCheck;

        public bool IsCustomSpellCheckEnabled
        {
            get => _isSpellCheckEnabled;
            set
            {
                _isSpellCheckEnabled = value;
                if (!value)
                    ClearSpellCheckHighlights();
                else
                    RunSpellCheck();
            }
        }

        public string CurrentLanguage
        {
            get => _currentLanguage;
            set
            {
                if (_currentLanguage != value)
                {
                    _currentLanguage = value;
                    if (_isSpellCheckEnabled)
                        RunSpellCheck();
                }
            }
        }

        public void SetSpellCheckService(SpellCheckService service)
        {
            _spellCheckService = service;
        }

        public void InitializeSpellCheck()
        {
            _spellCheckTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(600)
            };
            _spellCheckTimer.Tick += (s, e) =>
            {
                _spellCheckTimer.Stop();
                RunSpellCheck();
            };

            TextChanged += OnTextChangedForSpellCheck;

            // Handle scroll via mouse wheel to reposition underlines
            PreviewMouseWheel += OnPreviewMouseWheel;
        }

        private void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // When the user scrolls, invalidate the adorner so it recalculates
            // coordinates from TextPointers on the next render pass.
            _adorner?.InvalidateVisual();
        }

        private void OnTextChangedForSpellCheck(object sender, TextChangedEventArgs e)
        {
            if (_isRunningSpellCheck)
                return;

            if (!_isSpellCheckEnabled || _spellCheckService == null)
                return;

            _spellCheckTimer?.Stop();
            _spellCheckTimer?.Start();
        }

        public void RunSpellCheck()
        {
            if (!_isSpellCheckEnabled || _spellCheckService == null)
                return;

            if (_isRunningSpellCheck)
                return;

            try
            {
                _isRunningSpellCheck = true;

                var document = Document;
                if (document == null) return;

                // Collect misspelled word positions as text pointer ranges
                var misspelledRanges = new List<TextRange>();

                foreach (var block in document.Blocks)
                {
                    if (block is Paragraph para)
                    {
                        foreach (var inline in para.Inlines)
                        {
                            if (inline is Run run)
                            {
                                string runText = run.Text;
                                if (string.IsNullOrEmpty(runText))
                                    continue;

                                for (int i = 0; i < runText.Length; i++)
                                {
                                    if (!char.IsLetter(runText[i]))
                                        continue;

                                    int wordStart = i;
                                    while (i < runText.Length && char.IsLetter(runText[i]))
                                    {
                                        i++;
                                    }
                                    int wordEnd = i;

                                    string word = runText.Substring(wordStart, wordEnd - wordStart);
                                    if (word.Length <= 1)
                                        continue;

                                    if (!_spellCheckService.CheckSpelling(word, _currentLanguage))
                                    {
                                        var startPointer = run.ContentStart.GetPositionAtOffset(wordStart, LogicalDirection.Forward);
                                        var endPointer = run.ContentStart.GetPositionAtOffset(wordEnd, LogicalDirection.Forward);

                                        if (startPointer != null && endPointer != null)
                                        {
                                            misspelledRanges.Add(new TextRange(startPointer, endPointer));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                UpdateAdorner(misspelledRanges);
            }
            catch
            {
                // Silently ignore spell check errors
            }
            finally
            {
                _isRunningSpellCheck = false;
            }
        }

        private void UpdateAdorner(List<TextRange> misspelledRanges)
        {
            if (_adorner == null)
            {
                _adorner = new SpellCheckAdorner(this);
                var layer = AdornerLayer.GetAdornerLayer(this);
                if (layer != null)
                {
                    layer.Add(_adorner);
                }
            }

            _adorner?.UpdateMisspelledRanges(misspelledRanges);
        }

        public void ClearSpellCheckHighlights()
        {
            _adorner?.UpdateMisspelledRanges(new List<TextRange>());
        }

        public void Cleanup()
        {
            _spellCheckTimer?.Stop();
            _spellCheckTimer = null;
            TextChanged -= OnTextChangedForSpellCheck;
            PreviewMouseWheel -= OnPreviewMouseWheel;

            if (_adorner != null)
            {
                var layer = AdornerLayer.GetAdornerLayer(this);
                if (layer != null)
                {
                    layer.Remove(_adorner);
                }
                _adorner = null;
            }
        }
    }

    /// <summary>
    /// Custom Adorner that draws red squiggly underlines under misspelled words.
    /// Uses TextPointer ranges and recalculates coordinates on every render.
    /// Draws directly with DrawingContext for maximum performance.
    /// </summary>
    public class SpellCheckAdorner : Adorner
    {
        private List<TextRange> _misspelledRanges = new List<TextRange>();
        private readonly Pen _squigglyPen;

        public SpellCheckAdorner(UIElement adornedElement) : base(adornedElement)
        {
            IsHitTestVisible = false;

            _squigglyPen = new Pen(Brushes.Red, 1.5);
            _squigglyPen.DashStyle = new DashStyle(new double[] { 2.0, 2.0 }, 0);
            _squigglyPen.Freeze();
        }

        public void UpdateMisspelledRanges(List<TextRange> ranges)
        {
            _misspelledRanges = ranges;
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            foreach (var range in _misspelledRanges)
            {
                try
                {
                    var startRect = range.Start.GetCharacterRect(LogicalDirection.Forward);
                    var endRect = range.End.GetCharacterRect(LogicalDirection.Forward);

                    double y = startRect.Bottom - 1;
                    double x = startRect.Left;
                    double width = Math.Max(0, endRect.Right - startRect.Left);

                    if (width <= 0) continue;

                    // Draw squiggly line directly using poly-line for performance
                    var points = new List<Point>();
                    double step = 4.0;
                    double amplitude = 2.0;
                    for (double xi = x; xi < x + width; xi += step)
                    {
                        double nextX = Math.Min(xi + step, x + width);
                        double midY = y + amplitude;
                        points.Add(new Point((xi + nextX) / 2, midY));
                        points.Add(new Point(nextX, y));
                    }

                    if (points.Count > 0)
                    {
                        var figure = new PathFigure(new Point(x, y), new List<PathSegment>
                        {
                            new PolyLineSegment(points, true)
                        }, false);
                        figure.Freeze();

                        var pathGeometry = new PathGeometry(new[] { figure });
                        pathGeometry.Freeze();

                        drawingContext.DrawGeometry(null, _squigglyPen, pathGeometry);
                    }
                }
                catch
                {
                    // Skip if text pointer is no longer valid
                }
            }
        }
    }
}