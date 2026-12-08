using System.Linq.Expressions;
using DLL.Queries;
using Domain.Models;

namespace DLL.Repository
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task<List<Movie>> SearchAsync(
            Expression<Func<Movie, bool>> predicate,
            int page,
            int pageSize);

        Task DeleteByIdAsync(int id);

        Task UpdateMovieAsync(Movie movie);

        Task<IEnumerable<Movie>> GetPublishedMoviesAsync();

        Task<Movie?> GetPublishedByIdAsync(int id);
    }

}