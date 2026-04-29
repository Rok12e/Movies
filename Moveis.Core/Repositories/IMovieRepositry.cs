using Moveis.Core.Entities;
using Movies.Core.Repositories.Base;

namespace Movies.Core.Repositories
{
    public interface IMovieRepository : IRepository<Movie>
    {
        //custom methods for Movie repository can be added here
        Task<IEnumerable<Movie>> GetMoviesByDirectorAsync(string directorName);

    }
}
