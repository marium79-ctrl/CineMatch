using System.Collections.Generic;
using System.Threading.Tasks;
using CineMatch.Models;
using CineMatch.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineMatch.Controllers
{
    public class RecommendationsController : Controller
    {
        private readonly TMDBService _tmdbService;
        private readonly RecommendationService _recommendationService;

        public RecommendationsController(
            TMDBService tmdbService,
            RecommendationService recommendationService)
        {
            _tmdbService = tmdbService;
            _recommendationService = recommendationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var genres = await _tmdbService.GetMovieGenresAsync();

            var model = new RecommendationViewModel
            {
                Genres = genres
            };

            ViewBag.Languages = GetLanguages();

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(RecommendationViewModel preferences)
        {
            var movies = await _tmdbService.GetPopularMoviesAsync();

            var genres = await _tmdbService.GetMovieGenresAsync();

            preferences.Genres = genres;

            preferences.RecommendedMovies =
                _recommendationService.GetRecommendations(movies, preferences);

            ViewBag.Languages = GetLanguages();

            return View(preferences);
        }

        private List<string> GetLanguages()
        {
            return new List<string>
            {
                "en",
                "hi",
                "ur",
                "fr",
                "es",
                "ko",
                "ja",
                "zh"
            };
        }
    }
}
