namespace MvcWeb1.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = default!;
        public List<Review> Reviews { get; set; } = new();

        public double AverageUserRating { get; set; }
        public int ReviewCount { get; set; }

        public bool IsFavorite { get; set; }
        public bool IsAuthenticated { get; set; }
        public string? CurrentUserId { get; set; }
        public bool IsAdmin { get; set; }
    }
}
