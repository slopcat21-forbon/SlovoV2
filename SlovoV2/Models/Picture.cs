using System.Text.Json.Serialization;

namespace SlovoV2.Models
{
    /// <summary>
    /// Represents a picture (image) in a project.
    /// Stores a reference to the image file on disk.
    /// </summary>
    public class Picture
    {
        /// <summary>
        /// Gets or sets the unique identifier of the picture.
        /// </summary>
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the display name of the picture.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the description of the picture.
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the full file path to the image on disk.
        /// </summary>
        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the order index of the picture within the project.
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
        /// Returns a summary string of the picture.
        /// </summary>
        public override string ToString()
        {
            return $"{OrderIndex + 1}. {Name}";
        }
    }
}