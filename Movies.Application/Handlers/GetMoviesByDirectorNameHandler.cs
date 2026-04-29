using MediatR;
using Movies.Application.Mappers;
using Movies.Application.Queries;
using Movies.Application.Responses;
using Movies.Core.Repositories;

namespace Movies.Application.Handlers
{
    public class GetMoviesByDirectorNameHandler : IRequestHandler<GetMoviesByDirectorNameQuery, IEnumerable<MovieRespones>>
    {
        private readonly IMovieRepository _movieRepository;

        public GetMoviesByDirectorNameHandler(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }
        public async Task<IEnumerable<MovieRespones>> Handle(GetMoviesByDirectorNameQuery request, CancellationToken cancellationToken)
        {
              var movies = await _movieRepository.GetMoviesByDirectorAsync(request.DirectorName);
              var movieResponsesList =MovieMapper.Mapper.Map<IEnumerable<MovieRespones>>(movies);
              return movieResponsesList;
        }
    }
}
