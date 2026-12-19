
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CineMatch.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        public string Overview { get; set; } = string.Empty;

        [JsonPropertyName("poster_path")]
        public string PosterPath { get; set; } = string.Empty;

        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; } = string.Empty;

        [JsonPropertyName("vote_average")]
        public double VoteAverage { get; set; }

        [JsonPropertyName("genre_ids")]
        public List<int> GenreIds { get; set; } = new List<int>();

        [JsonPropertyName("original_language")]
        public string OriginalLanguage { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public double Rating { get; set; }

        public string PosterUrl { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}

