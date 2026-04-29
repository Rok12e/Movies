using Microsoft.EntityFrameworkCore;
using Moveis.Core.Entities;

namespace Movies.Infrastructure.Data
{
    public class MovieContext:DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }
        public DbSet<Movie> Movies { get; set; }

    }
}
