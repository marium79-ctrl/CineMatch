
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using CineMatch.Models;

namespace CineMatch.Services
{
    public class TMDBService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public TMDBService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;

            _apiKey = configuration["TMDB:ApiKey"]
                ?? throw new Exception("TMDB API Key not found!");
        }

        public async Task<List<Movie>> GetPopularMoviesAsync()
        {
            string url = $"https://api.themoviedb.org/3/movie/popular?api_key={_apiKey}";

            string response = await _httpClient.GetStringAsync(url);

            MovieResponse? movieResponse =
                JsonSerializer.Deserialize<MovieResponse>(response);

            return movieResponse?.Results ?? new List<Movie>();
        }
        public async Task<List<Movie>> SearchMoviesAsync(string query)
        {
            string url = $"https://api.themoviedb.org/3/search/movie?api_key={_apiKey}&query={Uri.EscapeDataString(query)}";

            string response = await _httpClient.GetStringAsync(url);

           MovieResponse? movieResponse =
                JsonSerializer.Deserialize<MovieResponse>(response);

            return movieResponse?.Results ?? new List<Movie>();
        }
        public async Task<List<MovieGenre>> GetMovieGenresAsync()
        {
            string url = $"https://api.themoviedb.org/3/genre/movie/list?api_key={_apiKey}";

            string response = await _httpClient.GetStringAsync(url);

            MovieGenreResponse? genreResponse =
                JsonSerializer.Deserialize<MovieGenreResponse>(response);

            return genreResponse?.Genres ?? new List<MovieGenre>();
        }
        public async Task<MovieResponse> GetMoviesByGenreAsync(int genreId, int page = 1)
        {
            string url = $"https://api.themoviedb.org/3/discover/movie?api_key={_apiKey}&with_genres={genreId}&page={page}";

            string response = await _httpClient.GetStringAsync(url);

            MovieResponse? movieResponse =
                JsonSerializer.Deserialize<MovieResponse>(response);

            return movieResponse ?? new MovieResponse();
        }
    }
}
