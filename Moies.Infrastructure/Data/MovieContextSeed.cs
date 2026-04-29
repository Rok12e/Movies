using Microsoft.Extensions.Logging;
using Moveis.Core.Entities;

namespace Movies.Infrastructure.Data
{
    public class MovieContextSeed
    {
        public static async Task SeedAsync(MovieContext movieContext, ILoggerFactory loggerFactory, int? retry = 0)
        {
            int retryForAvailability = retry.Value;
            try
            {
                await movieContext.Database.EnsureCreatedAsync();
                if (!movieContext.Movies.Any())
                {
                    movieContext.Movies.AddRange(GetMovies());
                    await movieContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                if (retryForAvailability < 3)
                {
                    retryForAvailability++;
                    var logger = loggerFactory.CreateLogger<MovieContextSeed>();
                    logger.LogError(ex, "An error occurred while seeding the database.");
                    await SeedAsync(movieContext, loggerFactory, retryForAvailability);
                }
            }
        }

        private static IEnumerable<Movie> GetMovies()
        {
            return new List<Movie>()
        {
            new Movie
            {
                MovieName = "The Shawshank Redemption",
                DirectorName = "Drama",
                ReleaseYear = "1994"
            },
            new Movie
            {
                MovieName = "The Godfather",
                DirectorName = "Crime",
                ReleaseYear ="1972"

            },
            new Movie
            {
                MovieName = "The Dark Knight",
                DirectorName = "Action",
                ReleaseYear = "2008"

            }
        };
        }
    }
}
