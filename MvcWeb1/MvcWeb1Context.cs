using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class MvcWeb1Context(DbContextOptions<MvcWeb1Context> options) : IdentityDbContext(options)
{
    public DbSet<MvcWeb1.Models.Movie> Movies { get; set; } = default!;
    public DbSet<MvcWeb1.Models.Review> Reviews { get; set; } = default!;
    public DbSet<MvcWeb1.Models.Favorite> Favorites { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // A user can favorite a given movie only once.
        builder.Entity<MvcWeb1.Models.Favorite>()
            .HasIndex(f => new { f.UserId, f.MovieId })
            .IsUnique();
    }
}
