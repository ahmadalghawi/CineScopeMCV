namespace MvcWeb1.Models
{
    public class DashboardViewModel
    {
        public int TotalMovies { get; set; }
        public int TotalUsers { get; set; }
        public int TotalReviews { get; set; }
        public int TotalFavorites { get; set; }

        public Movie? TopRatedMovie { get; set; }

        public List<GenreCount> TopGenres { get; set; } = new();
        public List<TitleCount> MostReviewed { get; set; } = new();
        public List<RecentReview> RecentReviews { get; set; } = new();
        public List<DayCount> Activity { get; set; } = new();
    }

    public class DayCount
    {
        public string Label { get; set; } = "";
        public int Count { get; set; }
    }

    public class GenreCount
    {
        public string Genre { get; set; } = "";
        public int Count { get; set; }
    }

    public class TitleCount
    {
        public string Title { get; set; } = "";
        public int Count { get; set; }
    }

    public class RecentReview
    {
        public string UserName { get; set; } = "";
        public string MovieTitle { get; set; } = "";
        public int Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
