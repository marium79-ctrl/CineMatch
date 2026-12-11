
using CineMatch.Models;
using CineMatch.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineMatch.Controllers
{
    public class MoviesController : Controller
    {
        private readonly TMDBService _tmdbService;
        private readonly MovieSearch _movieSearch;

        public MoviesController(TMDBService tmdbService, MovieSearch movieSearch)
        {
            _tmdbService = tmdbService;
            _movieSearch = movieSearch;
        }

        public async Task<IActionResult> Index()
        {
            var movies = await _tmdbService.GetPopularMoviesAsync();

            var genres = await _tmdbService.GetMovieGenresAsync();

            ViewBag.Genres = genres;

            return View(movies);
        }
        public async Task<IActionResult> Search(string query)
        {
            var genres = await _tmdbService.GetMovieGenresAsync();
            ViewBag.Genres = genres;

            if (string.IsNullOrEmpty(query))
            {
                return View("Index", new List<Movie>());
            }

            var movies = await _tmdbService.SearchMoviesAsync(query);

            var searchedMovies = _movieSearch.LinearSearch(movies, query);

            return View("Index", searchedMovies);
        }
        public async Task<IActionResult> Suggestions(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new List<Movie>());
            }

            var movies = await _tmdbService.SearchMoviesAsync(query);

            var searchedMovies = _movieSearch.LinearSearch(movies, query);

            return Json(searchedMovies.Take(5).Select(movie => new
            {
                movie.Id,
                movie.Title,
                movie.PosterPath
            }));
        }
        public async Task<IActionResult> Genre(int genreId, int page = 1)
        {
            var response = await _tmdbService.GetMoviesByGenreAsync(genreId, page);

            var genres = await _tmdbService.GetMovieGenresAsync();

            ViewBag.Genres = genres;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = response.TotalPages;
            ViewBag.SelectedGenreId = genreId;

            return View("Index", response.Results);
        }
    }
}
