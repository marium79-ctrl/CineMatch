using System.Text.Json.Serialization;

namespace CineMatch.Models
{
    public class MovieGenre
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
