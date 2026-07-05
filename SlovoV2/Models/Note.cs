using System.Text.Json.Serialization;

namespace SlovoV2.Models
{
    /// <summary>
    /// Represents a note in a project.
    /// </summary>
    public class Note
    {
        /// <summary>
        /// Gets or sets the unique identifier of the note.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the note title.
        /// </summary>
        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the note content.
        /// </summary>
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the order index of the note within the project.
        /// </summary>
        [JsonPropertyName("orderIndex")]
        public int OrderIndex { get; set; }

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
        /// Returns a summary string of the note.
        /// </summary>
        public override string ToString()
        {
            return $"{OrderIndex + 1}. {Title}";
        }
    }
}