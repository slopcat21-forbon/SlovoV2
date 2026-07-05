using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Documents;

namespace SlovoV2.Services
{
    /// <summary>
    /// Serializable settings for default style, persisted to a JSON file.
    /// Also stores document-level settings like PagePadding for the editor.
    /// </summary>
    public class StyleSettings
    {
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SlovoV2",
            "style_settings.json");

        // --- Основной стиль (обычный текст) ---
        public string FontFamily { get; set; } = "Georgia";
        public double FontSize { get; set; } = 14;
        public double Indent { get; set; } = 0;
        public double FirstLineIndent { get; set; } = 0;
        public string Alignment { get; set; } = "Left";
        public double LineSpacing { get; set; } = 1.5;

        // --- Стиль "Заголовок" ---
        public string HeadingFontFamily { get; set; } = "Georgia";
        public double HeadingFontSize { get; set; } = 18;
        public double HeadingIndent { get; set; } = 0;
        public double HeadingFirstLineIndent { get; set; } = 0;
        public string HeadingAlignment { get; set; } = "Center";
        public double HeadingLineSpacing { get; set; } = 1.5;
        public string HeadingFontWeight { get; set; } = "Bold";

        // --- Стиль "Эпиграф" ---
        public string EpigraphFontFamily { get; set; } = "Georgia";
        public double EpigraphFontSize { get; set; } = 12;
        public double EpigraphIndent { get; set; } = 200;
        public double EpigraphFirstLineIndent { get; set; } = 0;
        public string EpigraphAlignment { get; set; } = "Right";
        public double EpigraphLineSpacing { get; set; } = 1.2;
        public string EpigraphFontStyle { get; set; } = "Italic";

        // --- Параметры документа (отступы редактора) ---
        /// <summary>
        /// PagePadding for the FlowDocument inside the editor (left, top, right, bottom).
        /// Stored as a comma-separated string e.g. "10,10,10,10".
        /// </summary>
        public string PagePadding { get; set; } = "10,10,10,10";

        /// <summary>
        /// Gets PagePadding as a Thickness.
        /// </summary>
        public Thickness GetPagePadding()
        {
            try
            {
                var parts = PagePadding.Split(',');
                if (parts.Length == 4 &&
                    double.TryParse(parts[0], out double left) &&
                    double.TryParse(parts[1], out double top) &&
                    double.TryParse(parts[2], out double right) &&
                    double.TryParse(parts[3], out double bottom))
                {
                    return new Thickness(left, top, right, bottom);
                }
            }
            catch { }
            return new Thickness(10);
        }

        /// <summary>
        /// Sets PagePadding from a Thickness.
        /// </summary>
        public void SetPagePadding(Thickness thickness)
        {
            PagePadding = $"{thickness.Left},{thickness.Top},{thickness.Right},{thickness.Bottom}";
        }

        public TextAlignment GetAlignment(string alignment) => alignment switch
        {
            "Center" => TextAlignment.Center,
            "Right" => TextAlignment.Right,
            "Justify" => TextAlignment.Justify,
            _ => TextAlignment.Left
        };

        public TextAlignment GetAlignment() => GetAlignment(Alignment);

        public FontWeight GetFontWeight(string weight) => weight switch
        {
            "Bold" => FontWeights.Bold,
            _ => FontWeights.Normal
        };

        public FontStyle GetFontStyle(string style) => style switch
        {
            "Italic" => FontStyles.Italic,
            _ => FontStyles.Normal
        };

        public static void SaveToFile(StyleSettings settings)
        {
            var dir = Path.GetDirectoryName(ConfigPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(ConfigPath, json);
        }

        public static StyleSettings LoadFromFile()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    var json = File.ReadAllText(ConfigPath);
                    var settings = JsonSerializer.Deserialize<StyleSettings>(json);
                    if (settings != null)
                        return settings;
                }
            }
            catch
            {
                // If file is corrupted or unreadable, return defaults
            }

            return new StyleSettings();
        }
    }
}