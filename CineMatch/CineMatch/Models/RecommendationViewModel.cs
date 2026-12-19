using System.Collections.Generic;

namespace CineMatch.Models
{
    public class RecommendationViewModel
    {
        public int SelectedGenreId { get; set; }

        public string SelectedLanguage { get; set; } = string.Empty;

        public double MinimumRating { get; set; }

        public List<MovieGenre> Genres { get; set; } = new List<MovieGenre>();

        public List<Movie> RecommendedMovies { get; set; } = new List<Movie>();
    }
}