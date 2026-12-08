using System.Linq.Expressions;
using AutoMapper;
using Bll.DTO;
using DLL.Repository;
using Domain.Models;

namespace Bll.Service
{
    public class MovieService(
        IMovieRepository _movieRepository,
        IMapper _mapper) : IMovieService
    {
        public async Task<List<MovieDto>> GetAllMoviesAsync() =>
            _mapper.Map<List<MovieDto>>(
                await _movieRepository.GetAllAsync());

        public async Task<MovieDto?> GetMovieByIdAsync(int id) =>
            _mapper.Map<MovieDto>(
                await _movieRepository.GetByIdAsync(id));

        public async Task AddMovieAsync(Movie movie)
        {
            await _movieRepository.CreateAsync(movie);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task<List<MovieDto>> GetPublishedMoviesAsync()
        {
            var movies = await _movieRepository.GetPublishedMoviesAsync();
            return _mapper.Map<List<MovieDto>>(movies);
        }

        public async Task<MovieDto?> GetPublishedMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetPublishedByIdAsync(id);
            return _mapper.Map<MovieDto?>(movie);
        }

        public async Task<List<MovieDto>> SearchPublishedMoviesAsync(
            MovieSearchParameters parameters)
        {
            int page = Math.Max(parameters.Page, 1);

            int pageSize = parameters.PageSize <= 0
                ? 10
                : Math.Min(parameters.PageSize, 50);

            Expression<Func<Movie, bool>> predicate =
                movie => movie.IsPublished;

            if (parameters.Id.HasValue)
            {
                predicate = And(
                    predicate,
                    movie => movie.Id == parameters.Id.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Name))
            {
                var name = parameters.Name.Trim();

                predicate = And(
                    predicate,
                    movie => movie.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Genre))
            {
                var genre = parameters.Genre.Trim();

                predicate = And(
                    predicate,
                    movie => movie.Genre.Contains(genre));
            }

            if (parameters.ReleaseYear.HasValue)
            {
                predicate = And(
                    predicate,
                    movie => movie.ReleaseYear == parameters.ReleaseYear.Value);
            }

            if (!string.IsNullOrWhiteSpace(parameters.Country))
            {
                var country = parameters.Country.Trim();

                predicate = And(
                    predicate,
                    movie => movie.Country.Contains(country));
            }

            if (!string.IsNullOrWhiteSpace(parameters.Keyword))
            {
                var keyword = parameters.Keyword.Trim();

                predicate = And(
                    predicate,
                    movie => movie.Name.Contains(keyword) ||
                             movie.Description.Contains(keyword));
            }

            var movies = await _movieRepository.SearchAsync(
                predicate,
                page,
                pageSize);

            return _mapper.Map<List<MovieDto>>(movies);
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            await _movieRepository.UpdateMovieAsync(movie);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            await _movieRepository.DeleteByIdAsync(id);
            await _movieRepository.SaveChangesAsync();
        }

        public async Task PublishMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
                return;

            movie.IsPublished = true;
            await _movieRepository.SaveChangesAsync();
        }

        public async Task UnpublishMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);

            if (movie == null)
                return;

            movie.IsPublished = false;
            await _movieRepository.SaveChangesAsync();
        }

        private static Expression<Func<Movie, bool>> And(
            Expression<Func<Movie, bool>> first,
            Expression<Func<Movie, bool>> second)
        {
            var parameter = Expression.Parameter(typeof(Movie), "movie");

            var firstBody = new ReplaceParameterVisitor(
                first.Parameters[0],
                parameter).Visit(first.Body);

            var secondBody = new ReplaceParameterVisitor(
                second.Parameters[0],
                parameter).Visit(second.Body);

            return Expression.Lambda<Func<Movie, bool>>(
                Expression.AndAlso(firstBody!, secondBody!),
                parameter);
        }

        private class ReplaceParameterVisitor(
            ParameterExpression oldParameter,
            ParameterExpression newParameter) : ExpressionVisitor
        {
            protected override Expression VisitParameter(ParameterExpression node)
            {
                return node == oldParameter
                    ? newParameter
                    : base.VisitParameter(node);
            }
        }
    }
}
