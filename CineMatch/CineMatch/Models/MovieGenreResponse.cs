using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CineMatch.Models
{
    public class MovieGenreResponse
    {
        [JsonPropertyName("genres")]
        public List<MovieGenre> Genres { get; set; } = new List<MovieGenre>();
    }
}