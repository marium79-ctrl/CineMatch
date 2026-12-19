using CineMatch.Models;
using CineMatch.Models;
using System;
using System.Collections.Generic;

namespace CineMatch.Services
{
    public class MovieStack
    {
        private Movie[] movies = new Movie[100];
        private int top = -1;

        // Push a recently viewed movie
        public void Push(Movie movie)
        {
            if (top == movies.Length - 1)
            {
                Console.WriteLine("History is full");
                return;
            }

            top++;
            movies[top] = movie;
        }

        // Remove the latest viewed movie
        public Movie? Pop()
        {
            if (top == -1)
            {
                return null;
            }

            Movie movie = movies[top];
            top--;

            return movie;
        }

        // Display recently viewed movies
        public List<Movie> Display()
        {
            List<Movie> history = new List<Movie>();

            for (int i = top; i >= 0; i--)
            {
                history.Add(movies[i]);
            }

            return history;
        }
    }
}