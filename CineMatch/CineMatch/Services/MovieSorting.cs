using CineMatch.Models;
using CineMatch.Models;
using System.Collections.Generic;

namespace CineMatch.Services
{
    public class MovieSorting
    {
        public List<Movie> SortByRating(List<Movie> movies)
        {
            
            List<Movie> sortedMovies = new List<Movie>(movies);

            // Sort movies by rating using Bubble Sort
            for (int i = 0; i < sortedMovies.Count - 1; i++)
            {
                for (int j = 0; j < sortedMovies.Count - i - 1; j++)
                {
                    if (sortedMovies[j].Rating <
                        sortedMovies[j + 1].Rating)
                    {
                        Movie temp = sortedMovies[j];

                        sortedMovies[j] = sortedMovies[j + 1];

                        sortedMovies[j + 1] = temp;
                    }
                }
            }

            return sortedMovies;
        }
    }
}