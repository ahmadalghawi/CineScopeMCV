using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MvcWeb1.Services
{
    // Talks to The Movie Database (TMDB) REST API.
    // Accepts either a v3 API key (used as ?api_key=) or a v4 Read Access Token (sent as a Bearer header).
    public class TmdbService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly string _imageBaseUrl;
        private readonly bool _useBearer;

        private static Dictionary<int, string>? _genreCache;
        private static readonly SemaphoreSlim _genreLock = new(1, 1);
        private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

        public TmdbService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Tmdb:ApiKey"] ?? "";
            _baseUrl = config["Tmdb:BaseUrl"] ?? "https://api.themoviedb.org/3";
            _imageBaseUrl = config["Tmdb:ImageBaseUrl"] ?? "https://image.tmdb.org/t/p/w500";

            // v4 tokens are JWTs (three dot-separated parts); v3 keys are plain hex.
            _useBearer = _apiKey.Count(c => c == '.') == 2;
            if (_useBearer)
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            }
        }

        // True once the user has pasted a real key/token into appsettings.json.
        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(_apiKey) && _apiKey != "YOUR_TMDB_API_KEY_HERE";

        // Builds a full URL, appending the v3 api_key only when not using a Bearer token.
        private string Url(string pathAndQuery)
        {
            if (_useBearer)
            {
                return _baseUrl + pathAndQuery;
            }
            var separator = pathAndQuery.Contains('?') ? "&" : "?";
            return $"{_baseUrl}{pathAndQuery}{separator}api_key={_apiKey}";
        }

        public async Task<List<TmdbResult>> SearchAsync(string query)
        {
            var url = Url($"/search/movie?include_adult=false&query={Uri.EscapeDataString(query)}");
            var resp = await _http.GetFromJsonAsync<TmdbListResponse>(url, _json);
            return await MapAsync(resp?.Results);
        }

        public async Task<List<TmdbResult>> GetTrendingAsync()
        {
            var url = Url("/trending/movie/week");
            var resp = await _http.GetFromJsonAsync<TmdbListResponse>(url, _json);
            return await MapAsync(resp?.Results);
        }

        public async Task<TmdbDetails?> GetDetailsAsync(int id)
        {
            var url = Url($"/movie/{id}");
            return await _http.GetFromJsonAsync<TmdbDetails>(url, _json);
        }

        public string BuildPosterUrl(string? path) =>
            string.IsNullOrEmpty(path) ? "" : _imageBaseUrl + path;

        private async Task<List<TmdbResult>> MapAsync(List<TmdbMovieDto>? items)
        {
            var results = new List<TmdbResult>();
            if (items == null)
            {
                return results;
            }

            var genres = await EnsureGenresAsync();
            foreach (var i in items)
            {
                results.Add(new TmdbResult
                {
                    Id = i.Id,
                    Title = i.Title ?? "(untitled)",
                    Year = ParseYear(i.ReleaseDate),
                    Overview = i.Overview ?? "",
                    PosterUrl = BuildPosterUrl(i.PosterPath),
                    Rating = Math.Round(i.VoteAverage, 1),
                    Genres = i.GenreIds != null
                        ? string.Join(", ", i.GenreIds.Where(genres.ContainsKey).Select(id => genres[id]))
                        : ""
                });
            }
            return results;
        }

        // Loads the TMDB genre id->name map once and caches it for the app lifetime.
        private async Task<Dictionary<int, string>> EnsureGenresAsync()
        {
            if (_genreCache != null)
            {
                return _genreCache;
            }

            await _genreLock.WaitAsync();
            try
            {
                if (_genreCache == null)
                {
                    var url = Url("/genre/movie/list");
                    var resp = await _http.GetFromJsonAsync<TmdbGenreListResponse>(url, _json);
                    _genreCache = resp?.Genres?.ToDictionary(g => g.Id, g => g.Name) ?? new Dictionary<int, string>();
                }
            }
            catch
            {
                return new Dictionary<int, string>();
            }
            finally
            {
                _genreLock.Release();
            }
            return _genreCache;
        }

        private static int ParseYear(string? releaseDate) =>
            DateTime.TryParse(releaseDate, out var d) ? d.Year : 0;
    }

    // ---------- TMDB API response shapes ----------
    public class TmdbListResponse
    {
        [JsonPropertyName("results")] public List<TmdbMovieDto>? Results { get; set; }
    }

    public class TmdbMovieDto
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("release_date")] public string? ReleaseDate { get; set; }
        [JsonPropertyName("overview")] public string? Overview { get; set; }
        [JsonPropertyName("poster_path")] public string? PosterPath { get; set; }
        [JsonPropertyName("vote_average")] public double VoteAverage { get; set; }
        [JsonPropertyName("genre_ids")] public List<int>? GenreIds { get; set; }
    }

    public class TmdbGenreListResponse
    {
        [JsonPropertyName("genres")] public List<TmdbGenre>? Genres { get; set; }
    }

    public class TmdbGenre
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; } = "";
    }

    public class TmdbDetails
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("title")] public string? Title { get; set; }
        [JsonPropertyName("release_date")] public string? ReleaseDate { get; set; }
        [JsonPropertyName("overview")] public string? Overview { get; set; }
        [JsonPropertyName("poster_path")] public string? PosterPath { get; set; }
        [JsonPropertyName("vote_average")] public double VoteAverage { get; set; }
        [JsonPropertyName("runtime")] public int Runtime { get; set; }
        [JsonPropertyName("genres")] public List<TmdbGenre>? Genres { get; set; }
    }

    // ---------- View model for search/trending results ----------
    public class TmdbResult
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public string Overview { get; set; } = "";
        public string PosterUrl { get; set; } = "";
        public double Rating { get; set; }
        public string Genres { get; set; } = "";
    }
}
