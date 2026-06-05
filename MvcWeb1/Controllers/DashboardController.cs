using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWeb1.Models;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly MvcWeb1Context _context;

    public DashboardController(MvcWeb1Context context)
    {
        _context = context;
    }

    // GET: /Dashboard
    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            TotalMovies = await _context.Movies.CountAsync(),
            TotalUsers = await _context.Users.CountAsync(),
            TotalReviews = await _context.Reviews.CountAsync(),
            TotalFavorites = await _context.Favorites.CountAsync(),
            TopRatedMovie = await _context.Movies
                .OrderByDescending(m => m.Rating)
                .FirstOrDefaultAsync(),
            TopGenres = await _context.Movies
                .GroupBy(m => m.Genre)
                .Select(g => new GenreCount { Genre = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(6)
                .ToListAsync(),
            RecentReviews = await _context.Reviews
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .Select(r => new RecentReview
                {
                    UserName = r.UserName,
                    MovieTitle = r.Movie!.Title,
                    Rating = r.Rating,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync()
        };

        // Most-reviewed movies: count reviews per movie, then attach titles.
        var reviewCounts = await _context.Reviews
            .GroupBy(r => r.MovieId)
            .Select(g => new { MovieId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync();

        var ids = reviewCounts.Select(x => x.MovieId).ToList();
        var titles = await _context.Movies
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Title);

        vm.MostReviewed = reviewCounts
            .Select(x => new TitleCount
            {
                Title = titles.TryGetValue(x.MovieId, out var t) ? t : "(deleted)",
                Count = x.Count
            })
            .ToList();

        // Review activity over the last 30 days (fill missing days with zero).
        var since = DateTime.Today.AddDays(-29);
        var daily = (await _context.Reviews
                .Where(r => r.CreatedAt >= since)
                .GroupBy(r => r.CreatedAt.Date)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToListAsync())
            .ToDictionary(x => x.Day, x => x.Count);

        for (var i = 0; i < 30; i++)
        {
            var day = since.AddDays(i);
            vm.Activity.Add(new DayCount
            {
                Label = day.ToString("MMM d"),
                Count = daily.TryGetValue(day, out var c) ? c : 0
            });
        }

        return View(vm);
    }
}
