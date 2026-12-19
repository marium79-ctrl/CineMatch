using System;
using System.Collections.Generic;
using CineMatch.Models;

namespace CineMatch.Services
{
    public class MovieSearch
    {
        public List<Movie> LinearSearch(List<Movie> movies, string searchText)
        {
            List<Movie> foundMovies = new List<Movie>();

            searchText = searchText.Trim().ToLower();
            Console.WriteLine("Search Text: [" + searchText + "]");
            Console.WriteLine("First Movie: [" + movies[0].Title + "]");

            for (int i = 0; i < movies.Count; i++)
            {
                string title = movies[i].Title.ToLower();

                if (title.Contains(searchText))
                {
                    foundMovies.Add(movies[i]);
                }
            }

            return foundMovies;
        }
    }
}