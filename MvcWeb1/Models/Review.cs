using System.ComponentModel.DataAnnotations;

namespace MvcWeb1.Models
{
    public class Review
    {
        public int Id { get; set; }

        // Link to the movie being reviewed.
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        // Who wrote it (AspNetUsers.Id) plus a display name snapshot.
        [Required]
        [StringLength(450)]
        public string UserId { get; set; } = string.Empty;

        [StringLength(256)]
        public string UserName { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
