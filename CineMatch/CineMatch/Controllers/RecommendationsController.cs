using Microsoft.AspNetCore.Mvc;
using CineMatch.Models;
using CineMatch.Services;
using System.Collections.Generic;

namespace CineMatch_Areeha.Controllers
{
    public class RecommendationsController : Controller
    {
        private MovieSorting _movieSorting;

        public RecommendationsController(MovieSorting movieSorting)
        {
            _movieSorting = movieSorting;
        }
        // Display moovies sorted by rating
        public IActionResult Index()
        {
            List<Movie> movies = new List<Movie>
            {
                new Movie { Title = "Inception", Genre = "Sci-Fi", Rating = 8.8 },
                new Movie { Title = "Interstellar", Genre = "Sci-Fi", Rating = 8.7 },
                new Movie { Title = "Titanic", Genre = "Romance", Rating = 7.9 },
                new Movie { Title = "The Dark Knight", Genre = "Action", Rating = 9.0 }
            };

            List<Movie> sortedMovies =
                _movieSorting.SortByRating(movies);

            return View(sortedMovies);
        }
    }
}