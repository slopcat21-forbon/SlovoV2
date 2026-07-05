using System.Text.Json.Serialization;

namespace SlovoV2.Models
{
    /// <summary>
    /// Represents metadata for a project.
    /// </summary>
    public class ProjectMeta
    {
        /// <summary>
        /// Gets or sets the unique identifier of the project.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the project name.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the project author.
        /// </summary>
        [JsonPropertyName("author")]
        public string Author { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the project description.
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the creation date.
        /// </summary>
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the last modification date.
        /// </summary>
        [JsonPropertyName("modifiedAt")]
        public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the project version.
        /// </summary>
        [JsonPropertyName("version")]
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// Gets or sets the project language.
        /// </summary>
        [JsonPropertyName("language")]
        public string Language { get; set; } = "ru-RU";

        /// <summary>
        /// Gets or sets the total word count across all chapters.
        /// </summary>
        [JsonPropertyName("totalWordCount")]
        public long TotalWordCount { get; set; }

        /// <summary>
        /// Gets or sets the total character count across all chapters.
        /// </summary>
        [JsonPropertyName("totalCharacterCount")]
        public long TotalCharacterCount { get; set; }

        /// <summary>
        /// Gets or sets the total character count excluding whitespace across all chapters.
        /// </summary>
        [JsonPropertyName("totalCharacterCountWithoutSpaces")]
        public long TotalCharacterCountWithoutSpaces { get; set; }

        /// <summary>
        /// Gets or sets the total number of author's sheets (1 sheet = 40,000 characters).
        /// </summary>
        [JsonPropertyName("totalAuthorSheets")]
        public double TotalAuthorSheets { get; set; }

        /// <summary>
        /// Returns a summary string of the project metadata.
        /// </summary>
        public override string ToString()
        {
            return $"{Name} v{Version} by {Author} — {CreatedAt:yyyy-MM-dd}";
        }
    }
}