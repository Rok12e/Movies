using MediatR;
using MediatR.Pipeline;
using Moveis.Core.Entities;
using Movies.Application.Command;
using Movies.Application.Mappers;
using Movies.Application.Responses;
using Movies.Core.Repositories;

namespace Movies.Application.Handlers
{
    public class CreateMovieCommandHandler:IRequestHandler<CreateMovieComand, MovieRespones>
    {
        private readonly IMovieRepository _movieRepository;

        public CreateMovieCommandHandler(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }
        public async Task<MovieRespones> Handle(CreateMovieComand request, CancellationToken cancellationToken)
        {
            var movie = MovieMapper.Mapper.Map<Movie>(request);
            if (movie == null)
            {
                throw new ApplicationException("There is an issue with mapping");
            }
            var createdMovie = await _movieRepository.AddAsync(movie);
            var respones = MovieMapper.Mapper.Map<MovieRespones>(createdMovie);
            return respones;
        }
    }
}
