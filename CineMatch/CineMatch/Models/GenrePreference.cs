
using System.Collections.Generic;

namespace CineMatch.Models
{
    public class GenrePreference
    {
        // Available movie genres
        public string[] AvailableGenres { get; set; } =
        {
            "Action",
            "Comedy",
            "Horror",
            "Romance",
            "Sci-Fi",
            "Thriller",
            "Drama",
            "Animation"
        };

        // Genres selected by the user
        public List<string> SelectedGenres { get; set; }
            = new List<string>();

        // Save selected genres
        public void SavePreferences(List<string> genres)
        {
            SelectedGenres = genres ?? new List<string>();
        }
    }
}
