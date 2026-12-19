using System.Collections.Generic;
using System.Linq;
using CineMatch.Models;

namespace CineMatch.Services
{
    public class RecommendationService
    {
        public List<Movie> GetRecommendations(
            List<Movie> movies,
            RecommendationViewModel preferences)
        {
            var recommendedMovies = movies;

            // Filter by Genre
            if (preferences.SelectedGenreId != 0)
            {
                recommendedMovies = recommendedMovies
                    .Where(movie => movie.GenreIds.Contains(preferences.SelectedGenreId))
                    .ToList();
            }

            // Filter by Language
            if (!string.IsNullOrEmpty(preferences.SelectedLanguage))
            {
                recommendedMovies = recommendedMovies
                    .Where(movie => movie.OriginalLanguage == preferences.SelectedLanguage)
                    .ToList();
            }

            // Filter by Minimum Rating
            recommendedMovies = recommendedMovies
                .Where(movie => movie.VoteAverage >= preferences.MinimumRating)
                .ToList();

            // Sort by highest rating
            recommendedMovies = recommendedMovies
                .OrderByDescending(movie => movie.VoteAverage)
                .ToList();

            return recommendedMovies;
        }
    }
}