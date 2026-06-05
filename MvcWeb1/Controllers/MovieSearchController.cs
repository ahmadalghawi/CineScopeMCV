using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcWeb1.Models;
using MvcWeb1.Services;

// Admins search TMDB and import movies into the local library.
[Authorize(Roles = "Admin")]
public class MovieSearchController : Controller
{
    private readonly TmdbService _tmdb;
    private readonly MvcWeb1Context _context;

    public MovieSearchController(TmdbService tmdb, MvcWeb1Context context)
    {
        _tmdb = tmdb;
        _context = context;
    }

    // GET: MovieSearch?q=batman  (no query => trending this week)
    public async Task<IActionResult> Index(string? q)
    {
        ViewBag.Query = q;

        if (!_tmdb.IsConfigured)
        {
            ViewBag.NotConfigured = true;
            return View(new List<TmdbResult>());
        }

        try
        {
            ViewBag.IsTrending = string.IsNullOrWhiteSpace(q);
            var results = string.IsNullOrWhiteSpace(q)
                ? await _tmdb.GetTrendingAsync()
                : await _tmdb.SearchAsync(q);
            return View(results);
        }
        catch
        {
            ViewBag.Error = "Couldn't reach TMDB. Double-check your API key in appsettings.json and your connection.";
            return View(new List<TmdbResult>());
        }
    }

    // POST: MovieSearch/Import
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Import(int tmdbId, string? q)
    {
        var details = await _tmdb.GetDetailsAsync(tmdbId);
        if (details == null)
        {
            TempData["ImportError"] = "Could not fetch that movie from TMDB.";
            return RedirectToAction(nameof(Index), new { q });
        }

        var year = DateTime.TryParse(details.ReleaseDate, out var dt) ? dt.Year : 0;

        var movie = new Movie
        {
            Title = details.Title ?? "(untitled)",
            Genre = details.Genres?.FirstOrDefault()?.Name ?? "Unknown",
            ReleaseYear = year,
            Rating = Math.Round(details.VoteAverage, 1),
            Duration = details.Runtime,
            PosterUrl = _tmdb.BuildPosterUrl(details.PosterPath),
            Description = details.Overview
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        TempData["ImportSuccess"] = $"Imported \"{movie.Title}\" into your library.";
        return RedirectToAction(nameof(Index), new { q });
    }
}
