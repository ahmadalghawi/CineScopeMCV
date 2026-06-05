using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcWeb1.Models;

namespace MvcWeb1
{
    public static class SeedData
    {
        // Creates the Admin/Member roles and one demo user for each role.
        public static async Task InitializeIdentityAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            foreach (var role in new[] { "Admin", "Member" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserAsync(userManager, "admin@admin.com", "Abcd@1234", "Admin");
            await EnsureUserAsync(userManager, "member@member.com", "Abcd@1234", "Member");
        }

        private static async Task EnsureUserAsync(
            UserManager<IdentityUser> userManager, string email, string password, string role)
        {
            if (await userManager.FindByEmailAsync(email) is null)
            {
                var user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, role);
                }
            }
        }

        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new MvcWeb1Context(
                serviceProvider.GetRequiredService<DbContextOptions<MvcWeb1Context>>());

            // Only seed when the table is empty so we never duplicate.
            if (context.Movies.Any())
            {
                return;
            }

            context.Movies.AddRange(
                new Movie
                {
                    Title = "Inception",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2010,
                    Rating = 8.8,
                    Duration = 148,
                    PosterUrl = "https://placehold.co/400x600/0f172a/e2e8f0?text=Inception%0A%282010%29",
                    Description = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a CEO."
                },
                new Movie
                {
                    Title = "The Dark Knight",
                    Genre = "Action",
                    ReleaseYear = 2008,
                    Rating = 9.0,
                    Duration = 152,
                    PosterUrl = "https://placehold.co/400x600/450a0a/e2e8f0?text=The%20Dark%20Knight%0A%282008%29",
                    Description = "Batman faces the Joker, a criminal mastermind who plunges Gotham City into anarchy."
                },
                new Movie
                {
                    Title = "Interstellar",
                    Genre = "Sci-Fi",
                    ReleaseYear = 2014,
                    Rating = 8.6,
                    Duration = 169,
                    PosterUrl = "https://placehold.co/400x600/0f172a/e2e8f0?text=Interstellar%0A%282014%29",
                    Description = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival."
                },
                new Movie
                {
                    Title = "Parasite",
                    Genre = "Thriller",
                    ReleaseYear = 2019,
                    Rating = 8.5,
                    Duration = 132,
                    PosterUrl = "https://placehold.co/400x600/2e1065/e2e8f0?text=Parasite%0A%282019%29",
                    Description = "Greed and class discrimination threaten the newly formed symbiotic relationship between two families."
                },
                new Movie
                {
                    Title = "Dune",
                    Genre = "Adventure",
                    ReleaseYear = 2021,
                    Rating = 8.0,
                    Duration = 155,
                    PosterUrl = "https://placehold.co/400x600/14532d/e2e8f0?text=Dune%0A%282021%29",
                    Description = "A noble family becomes embroiled in a war for control over the galaxy's most valuable asset."
                },
                new Movie
                {
                    Title = "Joker",
                    Genre = "Drama",
                    ReleaseYear = 2019,
                    Rating = 8.4,
                    Duration = 122,
                    PosterUrl = "https://placehold.co/400x600/1c1917/e2e8f0?text=Joker%0A%282019%29",
                    Description = "A mentally troubled comedian embarks on a downward spiral that leads to the creation of an iconic villain."
                },
                new Movie
                {
                    Title = "The Matrix",
                    Genre = "Sci-Fi",
                    ReleaseYear = 1999,
                    Rating = 8.7,
                    Duration = 136,
                    PosterUrl = "https://placehold.co/400x600/0f172a/e2e8f0?text=The%20Matrix%0A%281999%29",
                    Description = "A hacker learns the true nature of his reality and his role in the war against its controllers."
                },
                new Movie
                {
                    Title = "Gladiator",
                    Genre = "Action",
                    ReleaseYear = 2000,
                    Rating = 8.5,
                    Duration = 155,
                    PosterUrl = "https://placehold.co/400x600/450a0a/e2e8f0?text=Gladiator%0A%282000%29",
                    Description = "A betrayed Roman general fights as a gladiator to avenge the murder of his family and his emperor."
                },
                new Movie
                {
                    Title = "Oppenheimer",
                    Genre = "Biography",
                    ReleaseYear = 2023,
                    Rating = 8.3,
                    Duration = 180,
                    PosterUrl = "https://placehold.co/400x600/1e293b/e2e8f0?text=Oppenheimer%0A%282023%29",
                    Description = "The story of J. Robert Oppenheimer and his role in the development of the atomic bomb."
                },
                new Movie
                {
                    Title = "Whiplash",
                    Genre = "Drama",
                    ReleaseYear = 2014,
                    Rating = 8.5,
                    Duration = 107,
                    PosterUrl = "https://placehold.co/400x600/1c1917/e2e8f0?text=Whiplash%0A%282014%29",
                    Description = "A promising young drummer enrolls at a music conservatory under a ruthless, abusive instructor."
                }
            );

            context.SaveChanges();
        }
    }
}
