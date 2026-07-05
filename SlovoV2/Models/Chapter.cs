using System.Text.Json.Serialization;

namespace SlovoV2.Models
{
    /// <summary>
    /// Represents a chapter within a project.
    /// </summary>
    public class Chapter
    {
        /// <summary>
        /// Gets or sets the unique identifier of the chapter.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the chapter title.
        /// </summary>
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the chapter content (text).
        /// </summary>
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the order index of the chapter within the project.
        /// </summary>
        [JsonPropertyName("orderIndex")]
        public int OrderIndex { get; set; }

        /// <summary>
        /// Gets or sets the chapter status (Draft, InProgress, Completed, Archived).
        /// </summary>
        [JsonPropertyName("status")]
        public ChapterStatus Status { get; set; } = ChapterStatus.Draft;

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
        /// Gets or sets optional notes for the chapter.
        /// </summary>
        [JsonPropertyName("notes")]
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Gets the word count of the chapter content.
        /// </summary>
        [JsonIgnore]
        public int WordCount => string.IsNullOrWhiteSpace(Content) ? 0 : Content.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries).Length;

        /// <summary>
        /// Gets the character count of the chapter content.
        /// </summary>
        [JsonIgnore]
        public int CharacterCount => Content?.Length ?? 0;

        /// <summary>
        /// Gets the character count excluding whitespace characters.
        /// </summary>
        [JsonIgnore]
        public int CharacterCountWithoutSpaces =>
            string.IsNullOrEmpty(Content)
                ? 0
                : Content.Count(c => !char.IsWhiteSpace(c));

        /// <summary>
        /// Gets the number of author's sheets (1 author's sheet = 40,000 characters).
        /// </summary>
        [JsonIgnore]
        public double AuthorSheets =>
            CharacterCountWithoutSpaces > 0
                ? Math.Round(CharacterCountWithoutSpaces / 40_000.0, 2)
                : 0;

        /// <summary>
        /// Returns a summary string of the chapter.
        /// </summary>
        public override string ToString()
        {
            return $"{OrderIndex + 1}. {Title} [{Status}] — {WordCount} words, {AuthorSheets:F2} auth.sheets";
        }
    }

    /// <summary>
    /// Defines the possible statuses of a chapter.
    /// </summary>
    public enum ChapterStatus
    {
        /// <summary>Chapter is in draft state.</summary>
        Draft = 0,

        /// <summary>Chapter is being written.</summary>
        InProgress = 1,

        /// <summary>Chapter is completed.</summary>
        Completed = 2,

        /// <summary>Chapter is archived.</summary>
        Archived = 3
    }
}