using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MvcWeb1.Models;

// Any signed-in user (Member or Admin) can review.
[Authorize]
public class ReviewsController : Controller
{
    private readonly MvcWeb1Context _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ReviewsController(MvcWeb1Context context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // POST: Reviews/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int movieId, int rating, string? comment)
    {
        if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
        {
            TempData["ReviewError"] = "Please choose a rating (1-5) and write a comment.";
            return RedirectToAction("Details", "Movies", new { id = movieId });
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        _context.Reviews.Add(new Review
        {
            MovieId = movieId,
            UserId = user.Id,
            UserName = user.Email ?? user.UserName ?? "User",
            Rating = rating,
            Comment = comment.Trim()
        });
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Movies", new { id = movieId });
    }

    // POST: Reviews/Delete/5  (author or Admin)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        if (review.UserId != userId && !User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var movieId = review.MovieId;
        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Movies", new { id = movieId });
    }
}
