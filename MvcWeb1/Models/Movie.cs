using System.ComponentModel.DataAnnotations;

namespace MvcWeb1.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string Genre { get; set; } = string.Empty;

        [Display(Name = "Release Year")]
        [Range(1888, 2100, ErrorMessage = "Enter a valid year.")]
        public int ReleaseYear { get; set; }

        [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10.")]
        public double Rating { get; set; }

        [Display(Name = "Duration (min)")]
        [Range(1, 1000, ErrorMessage = "Enter the duration in minutes.")]
        public int Duration { get; set; }

        [Display(Name = "Poster URL")]
        [DataType(DataType.Url)]
        [StringLength(500)]
        public string? PosterUrl { get; set; }

        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }
    }
}
