using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWeb1.Models;

// Public browsing. Admin create/edit/delete lives in AdminMoviesController.
public class MoviesController : Controller
{
    private readonly MvcWeb1Context _context;
    private readonly UserManager<IdentityUser> _userManager;

    public MoviesController(MvcWeb1Context context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Movies?searchString=...
    public async Task<IActionResult> Index(string searchString)
    {
        var movies = from m in _context.Movies
                     select m;

        if (!string.IsNullOrEmpty(searchString))
        {
            movies = movies.Where(m => m.Title.Contains(searchString));
        }

        ViewData["CurrentFilter"] = searchString;

        return View(await movies.OrderBy(m => m.Title).ToListAsync());
    }

    // GET: Movies/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movies
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null)
        {
            return NotFound();
        }

        var reviews = await _context.Reviews
            .Where(r => r.MovieId == movie.Id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        var userId = _userManager.GetUserId(User); // null when not signed in

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = reviews,
            ReviewCount = reviews.Count,
            AverageUserRating = reviews.Count > 0 ? Math.Round(reviews.Average(r => r.Rating), 1) : 0,
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            CurrentUserId = userId,
            IsAdmin = User.IsInRole("Admin"),
            IsFavorite = userId != null &&
                         await _context.Favorites.AnyAsync(f => f.MovieId == movie.Id && f.UserId == userId)
        };

        return View(vm);
    }
}
