using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWeb1.Models;

[Authorize]
public class FavoritesController : Controller
{
    private readonly MvcWeb1Context _context;
    private readonly UserManager<IdentityUser> _userManager;

    public FavoritesController(MvcWeb1Context context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // POST: Favorites/Toggle  (add if missing, remove if present)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int movieId, string? returnUrl)
    {
        var userId = _userManager.GetUserId(User)!;

        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.MovieId == movieId && f.UserId == userId);

        if (favorite == null)
        {
            _context.Favorites.Add(new Favorite { MovieId = movieId, UserId = userId });
        }
        else
        {
            _context.Favorites.Remove(favorite);
        }
        await _context.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        return RedirectToAction("Details", "Movies", new { id = movieId });
    }

    // GET: Favorites  (current user's favorite movies)
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;

        var movies = await _context.Favorites
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Include(f => f.Movie)
            .Select(f => f.Movie!)
            .ToListAsync();

        return View(movies);
    }
}
