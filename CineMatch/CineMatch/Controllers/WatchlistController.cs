
using Microsoft.AspNetCore.Mvc;
using CineMatch.Models;

namespace CineMatch.Controllers
{
    public class WatchlistController : Controller
    {
        private readonly WatchLaterLinkedList _watchLater;

        // Constructor
        public WatchlistController(WatchLaterLinkedList watchLater)
        {
            _watchLater = watchLater;
        }

        // Display all Watch Later movies
        public IActionResult Index()
        {
            var movies = _watchLater.GetAllMovies();

            return View(movies);
        }

        // Add a movie

        [HttpPost]
        public IActionResult Add(Movie movie)
        {
            if (movie == null)
            {
                TempData["ErrorMessage"] = "Invalid movie details.";
                return RedirectToAction("Index");
            }

            if (_watchLater.SearchMovie(movie.Id) != null)
            {
                TempData["ErrorMessage"] =
                    "This movie already exists in your Watch Later list!";

                return RedirectToAction("Index");
            }

            _watchLater.AddMovie(movie);

            TempData["SuccessMessage"] =
                "Movie added successfully to Watch Later!";

            return RedirectToAction("Index");
        }


        // Remove a movie
        [HttpPost]
        public IActionResult Remove(int id)
        {
            _watchLater.RemoveMovie(id);

            return RedirectToAction("Index");
        }
    }
}
