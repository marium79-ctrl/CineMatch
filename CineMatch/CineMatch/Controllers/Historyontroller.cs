
using CineMatch.Models;
using CineMatch.Services;
using Microsoft.AspNetCore.Mvc;

namespace CineMatch_Areeha.Controllers
{
    public class HistoryController : Controller
    {
        private MovieStack _movieStack;

        public HistoryController(MovieStack movieStack)
        {
            _movieStack = movieStack;
        }
        // display recently viewed movies
        public IActionResult Index()
        {
            return View(_movieStack.Display());
        }
        // Remove latest viewed movie from history
        public IActionResult RemoveLatest()
        {
            _movieStack.Pop();

            return RedirectToAction("Index");
        }
        // Add movies to recently viewed history
        public IActionResult AddSample()
        {
            if (_movieStack.Display().Count == 0)
            {
                _movieStack.Push(new Movie
                {
                    Title = "Inception",
                    Genre = "Sci-Fi",
                    Rating = 8.8
                });

                _movieStack.Push(new Movie
                {
                    Title = "Interstellar",
                    Genre = "Sci-Fi",
                    Rating = 8.7
                });

                _movieStack.Push(new Movie
                {
                    Title = "Titanic",
                    Genre = "Romance",
                    Rating = 7.9
                });
            }

            return RedirectToAction("Index");
        }
    }
}