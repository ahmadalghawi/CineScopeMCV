using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcWeb1.Models;
using System.Diagnostics;

namespace MvcWeb1.Controllers
{
    public class HomeController : Controller
    {
        private readonly MvcWeb1Context _context;

        public HomeController(MvcWeb1Context context)
        {
            _context = context;
        }

        // GET: /  (optionally filtered by genre)
        public async Task<IActionResult> Index(string genre)
        {
            // All distinct genres for the filter pills.
            ViewBag.Genres = await _context.Movies
                .Select(m => m.Genre)
                .Distinct()
                .OrderBy(g => g)
                .ToListAsync();

            ViewBag.CurrentGenre = genre;

            // Highest-rated movie becomes the hero banner.
            ViewBag.Hero = await _context.Movies
                .OrderByDescending(m => m.Rating)
                .FirstOrDefaultAsync();

            // Movie cards, filtered by genre when one is selected.
            var movies = _context.Movies.AsQueryable();
            if (!string.IsNullOrEmpty(genre))
            {
                movies = movies.Where(m => m.Genre == genre);
            }

            var list = await movies
                .OrderByDescending(m => m.Rating)
                .ToListAsync();

            return View(list);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ActionResult AboutUs()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
