
using System.Collections.Generic;

namespace CineMatch.Models
{
    public class WatchLaterLinkedList
    {
        // Node class
        private class Node
        {
            public Movie Data;
            public Node Next;

            public Node(Movie movie)
            {
                Data = movie;
                Next = null;
            }
        }

        // Head points to the first node
        private Node Head;

        // Count movies in the list
        public int Count { get; private set; }

        // Add movie at the end
        public void AddMovie(Movie movie)
        {
            Node newNode = new Node(movie);

            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                Node current = Head;

                while (current.Next != null)
                {
                    current = current.Next;
                }

                current.Next = newNode;
            }

            Count++;
        }

        // Display all movies
        public List<Movie> GetAllMovies()
        {
            List<Movie> movies = new List<Movie>();

            Node current = Head;

            while (current != null)
            {
                movies.Add(current.Data);
                current = current.Next;
            }

            return movies;
        }

        // Search movie by ID
        public Movie SearchMovie(int id)
        {
            Node current = Head;

            while (current != null)
            {
                if (current.Data.Id == id)
                {
                    return current.Data;
                }

                current = current.Next;
            }

            return null;
        }

        // Remove movie by ID
        public bool RemoveMovie(int id)
        {
            if (Head == null)
            {
                return false;
            }

            if (Head.Data.Id == id)
            {
                Head = Head.Next;
                Count--;
                return true;
            }

            Node current = Head;

            while (current.Next != null)
            {
                if (current.Next.Data.Id == id)
                {
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }

                current = current.Next;
            }

            return false;
        }
    }
}
