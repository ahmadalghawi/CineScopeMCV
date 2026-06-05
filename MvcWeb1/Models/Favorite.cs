using System.ComponentModel.DataAnnotations;

namespace MvcWeb1.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        // Owner (AspNetUsers.Id). Bounded length so it can be part of a unique index.
        [Required]
        [StringLength(450)]
        public string UserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
