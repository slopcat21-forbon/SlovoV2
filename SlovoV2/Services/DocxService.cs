using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using WpfParagraph = System.Windows.Documents.Paragraph;
using WpfRun = System.Windows.Documents.Run;
using WpfTextAlignment = System.Windows.TextAlignment;
using WpfFontFamily = System.Windows.Media.FontFamily;
using DocxParagraph = DocumentFormat.OpenXml.Wordprocessing.Paragraph;
using DocxRun = DocumentFormat.OpenXml.Wordprocessing.Run;
using DocxStyle = DocumentFormat.OpenXml.Wordprocessing.Style;
using DocxBold = DocumentFormat.OpenXml.Wordprocessing.Bold;
using DocxItalic = DocumentFormat.OpenXml.Wordprocessing.Italic;
using DocxUnderline = DocumentFormat.OpenXml.Wordprocessing.Underline;
using DocxText = DocumentFormat.OpenXml.Wordprocessing.Text;

namespace SlovoV2.Services
{
    /// <summary>
    /// Provides import/export of chapter content to/from .docx format.
    /// Preserves basic formatting: bold, italic, underline, font family, font size, alignment.
    /// Applies style definitions (Normal, Heading, Epigraph) for better Word compatibility.
    /// </summary>
    public static class DocxService
    {
        /// <summary>
        /// Exports the content of a FlowDocument to a .docx file.
        /// Preserves paragraph-level formatting: alignment, indentation, line spacing,
        /// and run-level formatting: bold, italic, underline, font family, font size.
        /// Also applies style definitions from StyleSettings for Normal, Heading, and Epigraph styles.
        /// </summary>
        public static void ExportToDocx(FlowDocument document, string filePath)
        {
            // Load style settings to apply as DOCX styles
            var styleSettings = StyleSettings.LoadFromFile();

            using var wordDocument = WordprocessingDocument.Create(filePath, DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
            var body = mainPart.Document.AppendChild(new DocumentFormat.OpenXml.Wordprocessing.Body());

            // --- Add style definitions for better Word compatibility ---
            var stylesPart = mainPart.AddNewPart<StyleDefinitionsPart>();
            var styles = new Styles();

            // Normal style (default paragraph style)
            var normalStyle = new DocxStyle
            {
                Type = StyleValues.Paragraph,
                StyleId = "Normal",
                Default = true
            };
            normalStyle.Append(new StyleName { Val = "Normal" });
            var normalStyleRunProps = new StyleRunProperties();
            normalStyleRunProps.RunFonts = new RunFonts { Ascii = styleSettings.FontFamily, HighAnsi = styleSettings.FontFamily };
            normalStyleRunProps.FontSize = new FontSize { Val = ((int)styleSettings.FontSize).ToString() };
            normalStyle.Append(normalStyleRunProps);
            var normalStyleParaProps = new StyleParagraphProperties();
            normalStyleParaProps.SpacingBetweenLines = new SpacingBetweenLines
            {
                Before = "0",
                After = "0",
                Line = ((int)(styleSettings.LineSpacing * 240)).ToString(),
                LineRule = LineSpacingRuleValues.Auto
            };
            normalStyleParaProps.Justification = new Justification
            {
                Val = MapAlignment(styleSettings.GetAlignment())
            };
            if (styleSettings.Indent > 0 || styleSettings.FirstLineIndent > 0)
            {
                var ind = new Indentation();
                if (styleSettings.Indent > 0)
                    ind.Left = ((int)(styleSettings.Indent * 20)).ToString();
                if (styleSettings.FirstLineIndent > 0)
                    ind.FirstLine = ((int)(styleSettings.FirstLineIndent * 20)).ToString();
                normalStyleParaProps.Indentation = ind;
            }
            normalStyle.Append(normalStyleParaProps);
            styles.Append(normalStyle);

            // Heading style
            var headingStyle = new DocxStyle
            {
                Type = StyleValues.Paragraph,
                StyleId = "Heading"
            };
            headingStyle.Append(new StyleName { Val = "Heading 1" });
            var headingStyleRunProps = new StyleRunProperties();
            headingStyleRunProps.RunFonts = new RunFonts { Ascii = styleSettings.HeadingFontFamily, HighAnsi = styleSettings.HeadingFontFamily };
            headingStyleRunProps.FontSize = new FontSize { Val = ((int)styleSettings.HeadingFontSize).ToString() };
            headingStyleRunProps.Bold = new DocxBold();
            headingStyle.Append(headingStyleRunProps);
            var headingStyleParaProps = new StyleParagraphProperties();
            headingStyleParaProps.SpacingBetweenLines = new SpacingBetweenLines
            {
                Before = "0",
                After = "0",
                Line = ((int)(styleSettings.HeadingLineSpacing * 240)).ToString(),
                LineRule = LineSpacingRuleValues.Auto
            };
            headingStyleParaProps.Justification = new Justification
            {
                Val = MapAlignment(styleSettings.GetAlignment(styleSettings.HeadingAlignment))
            };
            if (styleSettings.HeadingIndent > 0 || styleSettings.HeadingFirstLineIndent > 0)
            {
                var ind = new Indentation();
                if (styleSettings.HeadingIndent > 0)
                    ind.Left = ((int)(styleSettings.HeadingIndent * 20)).ToString();
                if (styleSettings.HeadingFirstLineIndent > 0)
                    ind.FirstLine = ((int)(styleSettings.HeadingFirstLineIndent * 20)).ToString();
                headingStyleParaProps.Indentation = ind;
            }
            headingStyle.Append(headingStyleParaProps);
            styles.Append(headingStyle);

            // Epigraph style
            var epigraphStyle = new DocxStyle
            {
                Type = StyleValues.Paragraph,
                StyleId = "Epigraph"
            };
            epigraphStyle.Append(new StyleName { Val = "Epigraph" });
            var epigraphStyleRunProps = new StyleRunProperties();
            epigraphStyleRunProps.RunFonts = new RunFonts { Ascii = styleSettings.EpigraphFontFamily, HighAnsi = styleSettings.EpigraphFontFamily };
            epigraphStyleRunProps.FontSize = new FontSize { Val = ((int)styleSettings.EpigraphFontSize).ToString() };
            epigraphStyleRunProps.Italic = new DocxItalic();
            epigraphStyle.Append(epigraphStyleRunProps);
            var epigraphStyleParaProps = new StyleParagraphProperties();
            epigraphStyleParaProps.SpacingBetweenLines = new SpacingBetweenLines
            {
                Before = "0",
                After = "0",
                Line = ((int)(styleSettings.EpigraphLineSpacing * 240)).ToString(),
                LineRule = LineSpacingRuleValues.Auto
            };
            epigraphStyleParaProps.Justification = new Justification
            {
                Val = MapAlignment(styleSettings.GetAlignment(styleSettings.EpigraphAlignment))
            };
            if (styleSettings.EpigraphIndent > 0 || styleSettings.EpigraphFirstLineIndent > 0)
            {
                var ind = new Indentation();
                if (styleSettings.EpigraphIndent > 0)
                    ind.Left = ((int)(styleSettings.EpigraphIndent * 20)).ToString();
                if (styleSettings.EpigraphFirstLineIndent > 0)
                    ind.FirstLine = ((int)(styleSettings.EpigraphFirstLineIndent * 20)).ToString();
                epigraphStyleParaProps.Indentation = ind;
            }
            epigraphStyle.Append(epigraphStyleParaProps);
            styles.Append(epigraphStyle);

            stylesPart.Styles = styles;

            // --- Export paragraphs ---
            foreach (var block in document.Blocks)
            {
                if (block is WpfParagraph wpfParagraph)
                {
                    var docxParagraph = new DocxParagraph();
                    var paragraphProperties = new ParagraphProperties();

                    // Detect style based on formatting
                    string? styleId = DetectStyle(wpfParagraph, styleSettings);
                    if (styleId != null)
                    {
                        paragraphProperties.ParagraphStyleId = new ParagraphStyleId { Val = styleId };
                    }

                    // Map alignment
                    var justificationVal = wpfParagraph.TextAlignment switch
                    {
                        WpfTextAlignment.Center => JustificationValues.Center,
                        WpfTextAlignment.Right => JustificationValues.Right,
                        WpfTextAlignment.Justify => JustificationValues.Both,
                        _ => JustificationValues.Left
                    };
                    paragraphProperties.Justification = new Justification { Val = justificationVal };

                    // Paragraph indentation (left margin and first-line indent)
                    if (wpfParagraph.Margin.Left > 0 || wpfParagraph.TextIndent > 0)
                    {
                        var indentation = new Indentation();
                        if (wpfParagraph.Margin.Left > 0)
                        {
                            // Convert WPF pixels to TWIPs (1 pixel ≈ 20 TWIPs at 96 DPI)
                            indentation.Left = ((int)(wpfParagraph.Margin.Left * 20)).ToString();
                        }
                        if (wpfParagraph.TextIndent > 0)
                        {
                            indentation.FirstLine = ((int)(wpfParagraph.TextIndent * 20)).ToString();
                        }
                        paragraphProperties.Indentation = indentation;
                    }

                    // Line spacing
                    double lineSpacingValue = 1.5; // default
                    if (wpfParagraph.LineStackingStrategy == LineStackingStrategy.BlockLineHeight &&
                        wpfParagraph.LineHeight > 0 && wpfParagraph.FontSize > 0)
                    {
                        lineSpacingValue = wpfParagraph.LineHeight / wpfParagraph.FontSize;
                    }
                    var spacing = new SpacingBetweenLines
                    {
                        Before = "0",
                        After = "0",
                        Line = ((int)(lineSpacingValue * 240)).ToString(),
                        LineRule = LineSpacingRuleValues.Auto
                    };
                    paragraphProperties.SpacingBetweenLines = spacing;

                    // Paragraph-level bold/italic
                    bool paragraphLevelBold = wpfParagraph.FontWeight == FontWeights.Bold;
                    bool paragraphLevelItalic = wpfParagraph.FontStyle == FontStyles.Italic;

                    docxParagraph.AppendChild(paragraphProperties);

                    foreach (var inline in wpfParagraph.Inlines)
                    {
                        if (inline is WpfRun run)
                        {
                            var docxRun = new DocxRun();
                            var runProperties = new RunProperties();

                            // Font family (from run or paragraph)
                            string? fontFamily = run.FontFamily?.Source;
                            if (string.IsNullOrEmpty(fontFamily))
                                fontFamily = wpfParagraph.FontFamily?.Source;
                            if (!string.IsNullOrEmpty(fontFamily))
                            {
                                runProperties.RunFonts = new RunFonts { Ascii = fontFamily, HighAnsi = fontFamily };
                            }

                            // Font size (from run or paragraph, WPF points to half-points)
                            double fontSize = run.FontSize > 0 ? run.FontSize : wpfParagraph.FontSize;
                            if (fontSize > 0)
                            {
                                runProperties.FontSize = new FontSize { Val = ((int)fontSize).ToString() };
                            }

                            // Bold (run-level overrides paragraph-level)
                            bool isBold = run.FontWeight == FontWeights.Bold || paragraphLevelBold;
                            if (isBold)
                            {
                                runProperties.Bold = new DocxBold();
                            }

                            // Italic (run-level overrides paragraph-level)
                            bool isItalic = run.FontStyle == FontStyles.Italic || paragraphLevelItalic;
                            if (isItalic)
                            {
                                runProperties.Italic = new DocxItalic();
                            }

                            // Underline
                            if (run.TextDecorations != null && run.TextDecorations.Count > 0)
                            {
                                runProperties.Underline = new DocxUnderline { Val = UnderlineValues.Single };
                            }

                            if (runProperties.HasChildren)
                            {
                                docxRun.AppendChild(runProperties);
                            }

                            docxRun.AppendChild(new DocxText(run.Text) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve });
                            docxParagraph.AppendChild(docxRun);
                        }
                    }

                    body.AppendChild(docxParagraph);
                }
            }

            mainPart.Document.Save();
        }

        /// <summary>
        /// Detects the style (Normal, Heading, Epigraph) based on paragraph formatting
        /// and returns the style ID to apply in DOCX.
        /// </summary>
        private static string? DetectStyle(WpfParagraph paragraph, StyleSettings settings)
        {
            // Heading detection: Bold + Center alignment
            bool isHeading = paragraph.FontWeight == FontWeights.Bold &&
                             paragraph.TextAlignment == WpfTextAlignment.Center;

            // Epigraph detection: Italic + Right alignment or large left margin
            bool isEpigraph = paragraph.FontStyle == FontStyles.Italic &&
                              (paragraph.TextAlignment == WpfTextAlignment.Right ||
                               paragraph.Margin.Left > 50);

            if (isHeading)
                return "Heading";
            if (isEpigraph)
                return "Epigraph";

            return null; // Normal is default
        }

        /// <summary>
        /// Maps WPF TextAlignment to DOCX JustificationValues.
        /// </summary>
        private static JustificationValues MapAlignment(System.Windows.TextAlignment alignment)
        {
            return alignment switch
            {
                System.Windows.TextAlignment.Center => JustificationValues.Center,
                System.Windows.TextAlignment.Right => JustificationValues.Right,
                System.Windows.TextAlignment.Justify => JustificationValues.Both,
                _ => JustificationValues.Left
            };
        }

        /// <summary>
        /// Imports content from a .docx file into a FlowDocument.
        /// Preserves paragraph-level formatting: alignment, indentation, line spacing,
        /// and run-level formatting: bold, italic, underline, font family, font size.
        /// Also detects and applies Heading/Epigraph styles based on paragraph style IDs.
        /// </summary>
        public static void ImportFromDocx(string filePath, FlowDocument targetDocument)
        {
            using var wordDocument = WordprocessingDocument.Open(filePath, false);
            var body = wordDocument.MainDocumentPart?.Document?.Body;
            if (body == null) return;

            // Load style settings for style detection
            var styleSettings = StyleSettings.LoadFromFile();

            targetDocument.Blocks.Clear();
            targetDocument.PagePadding = new Thickness(0);

            foreach (var docxParagraph in body.Elements<DocxParagraph>())
            {
                var wpfParagraph = new WpfParagraph
                {
                    Margin = new Thickness(0),
                    Padding = new Thickness(0)
                };

                var pp = docxParagraph.ParagraphProperties;

                // Detect style from paragraph style ID
                string? styleId = pp?.ParagraphStyleId?.Val?.Value;
                bool isHeadingStyle = styleId == "Heading" || styleId == "Heading 1";
                bool isEpigraphStyle = styleId == "Epigraph";

                // Read alignment
                if (pp?.Justification?.Val?.Value != null)
                {
                    var jv = pp.Justification.Val.Value;
                    if (jv == JustificationValues.Center)
                        wpfParagraph.TextAlignment = WpfTextAlignment.Center;
                    else if (jv == JustificationValues.Right)
                        wpfParagraph.TextAlignment = WpfTextAlignment.Right;
                    else if (jv == JustificationValues.Both)
                        wpfParagraph.TextAlignment = WpfTextAlignment.Justify;
                    else
                        wpfParagraph.TextAlignment = WpfTextAlignment.Left;
                }

                // Read paragraph indentation
                if (pp?.Indentation != null)
                {
                    double leftIndent = 0;
                    double firstLineIndent = 0;

                    if (pp.Indentation.Left?.Value != null &&
                        int.TryParse(pp.Indentation.Left.Value, out int leftTwips))
                    {
                        leftIndent = leftTwips * 96.0 / 1440.0;
                    }

                    if (pp.Indentation.FirstLine?.Value != null &&
                        int.TryParse(pp.Indentation.FirstLine.Value, out int firstLineTwips))
                    {
                        firstLineIndent = firstLineTwips * 96.0 / 1440.0;
                    }

                    if (leftIndent > 0)
                        wpfParagraph.Margin = new Thickness(leftIndent, 0, 0, 0);
                    if (firstLineIndent > 0)
                        wpfParagraph.TextIndent = firstLineIndent;
                }

                // Read line spacing
                if (pp?.SpacingBetweenLines?.Line?.Value != null &&
                    int.TryParse(pp.SpacingBetweenLines.Line.Value, out int lineTwips) &&
                    lineTwips > 0)
                {
                    double lineSpacing = lineTwips / 240.0;
                    double fontSize = 14; // default
                    wpfParagraph.LineHeight = fontSize * lineSpacing;
                    wpfParagraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                }

                // Apply style-based formatting if style was detected
                if (isHeadingStyle)
                {
                    wpfParagraph.FontFamily = new WpfFontFamily(styleSettings.HeadingFontFamily);
                    wpfParagraph.FontSize = styleSettings.HeadingFontSize;
                    wpfParagraph.FontWeight = FontWeights.Bold;
                    wpfParagraph.FontStyle = FontStyles.Normal;
                    wpfParagraph.TextAlignment = styleSettings.GetAlignment(styleSettings.HeadingAlignment);
                    wpfParagraph.LineHeight = styleSettings.HeadingFontSize * styleSettings.HeadingLineSpacing;
                    wpfParagraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                    wpfParagraph.Margin = new Thickness(styleSettings.HeadingIndent, 0, 0, 0);
                    wpfParagraph.TextIndent = styleSettings.HeadingFirstLineIndent;
                }
                else if (isEpigraphStyle)
                {
                    wpfParagraph.FontFamily = new WpfFontFamily(styleSettings.EpigraphFontFamily);
                    wpfParagraph.FontSize = styleSettings.EpigraphFontSize;
                    wpfParagraph.FontWeight = FontWeights.Normal;
                    wpfParagraph.FontStyle = FontStyles.Italic;
                    wpfParagraph.TextAlignment = styleSettings.GetAlignment(styleSettings.EpigraphAlignment);
                    wpfParagraph.LineHeight = styleSettings.EpigraphFontSize * styleSettings.EpigraphLineSpacing;
                    wpfParagraph.LineStackingStrategy = LineStackingStrategy.BlockLineHeight;
                    wpfParagraph.Margin = new Thickness(styleSettings.EpigraphIndent, 0, 0, 0);
                    wpfParagraph.TextIndent = styleSettings.EpigraphFirstLineIndent;
                }

                // Track if the entire paragraph has uniform bold/italic (paragraph-level style)
                bool allRunsBold = true;
                bool allRunsItalic = true;
                int runCount = 0;

                foreach (var docxRun in docxParagraph.Elements<DocxRun>())
                {
                    var text = docxRun.InnerText;
                    if (string.IsNullOrEmpty(text)) continue;

                    var run = new WpfRun(text);
                    var rp = docxRun.RunProperties;

                    if (rp != null)
                    {
                        // Font family
                        if (rp.RunFonts?.Ascii != null)
                        {
                            try { run.FontFamily = new WpfFontFamily(rp.RunFonts.Ascii); } catch { }
                        }

                        // Font size (half-points to WPF points)
                        if (rp.FontSize?.Val != null && int.TryParse(rp.FontSize.Val, out int halfPoints))
                        {
                            run.FontSize = halfPoints;
                        }

                        // Bold
                        if (rp.Bold != null)
                        {
                            run.FontWeight = FontWeights.Bold;
                        }
                        else
                        {
                            allRunsBold = false;
                        }

                        // Italic
                        if (rp.Italic != null)
                        {
                            run.FontStyle = FontStyles.Italic;
                        }
                        else
                        {
                            allRunsItalic = false;
                        }

                        // Underline
                        if (rp.Underline != null)
                        {
                            run.TextDecorations = TextDecorations.Underline;
                        }
                    }
                    else
                    {
                        allRunsBold = false;
                        allRunsItalic = false;
                    }

                    runCount++;
                    wpfParagraph.Inlines.Add(run);
                }

                // If all runs in the paragraph have the same bold/italic style,
                // set it at the paragraph level (for better style detection)
                if (runCount > 0)
                {
                    if (allRunsBold)
                        wpfParagraph.FontWeight = FontWeights.Bold;
                    if (allRunsItalic)
                        wpfParagraph.FontStyle = FontStyles.Italic;
                }

                targetDocument.Blocks.Add(wpfParagraph);
            }
        }
    }
}