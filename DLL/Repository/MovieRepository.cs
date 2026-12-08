using System.Linq.Expressions;
using DLL.Context;
using DLL.Queries;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repository
{
    public class MovieRepository(AppDbContext context) : IMovieRepository
    {
        public async Task CreateAsync(Movie entity)
        {
            await context.Movies.AddAsync(entity);
        }

        public async Task DeleteAsync(Movie entity)
        {
            context.Movies.Remove(entity);
        }

        public async Task DeleteByIdAsync(int id)
        {
            var movie = await context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie != null)
                context.Movies.Remove(movie);
        }

        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            return await context.Movies.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task UpdateAsync(Movie entity, string userId)
        {
            await UpdateMovieAsync(entity);
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            var existingMovie = await context.Movies
                .FirstOrDefaultAsync(m => m.Id == movie.Id);

            if (existingMovie != null)
            {
                existingMovie.Name = movie.Name;
                existingMovie.Description = movie.Description;
                existingMovie.ReleaseYear = movie.ReleaseYear;
                existingMovie.Genre = movie.Genre;
                existingMovie.Director = movie.Director;
                existingMovie.PosterUrl = movie.PosterUrl;
                existingMovie.MovieUrl = movie.MovieUrl;
                existingMovie.Keyword = movie.Keyword;
                existingMovie.Country = movie.Country;
            }
        }

        public async Task<IEnumerable<Movie>> GetPublishedMoviesAsync()
        {
            return await context.Movies
                .Where(m => m.IsPublished)
                .ToListAsync();
        }

        public async Task<Movie?> GetPublishedByIdAsync(int id)
        {
            return await context.Movies
                .FirstOrDefaultAsync(m => m.Id == id && m.IsPublished);
        }

        public async Task<List<Movie>> SearchAsync(
            Expression<Func<Movie, bool>> predicate,
            int page,
            int pageSize)
        {
            return await context.Movies
                .AsNoTracking()
                .Where(predicate)
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }

}
