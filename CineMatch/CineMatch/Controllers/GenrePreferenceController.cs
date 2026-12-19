
using Microsoft.AspNetCore.Mvc;
using CineMatch.Models;
using System.Collections.Generic;

namespace CineMatch.Controllers
{
    public class GenrePreferenceController : Controller
    {
        private readonly GenrePreference _preferences;

        // Constructor
        public GenrePreferenceController(GenrePreference preferences)
        {
            _preferences = preferences;
        }

        // Display available genres
        public IActionResult Index()
        {
            return View(_preferences);
        }

        // Save selected genres
        [HttpPost]
        public IActionResult Save(List<string> selectedGenres)
        {
            _preferences.SavePreferences(selectedGenres);

            return RedirectToAction("Index");
        }
    }
}
