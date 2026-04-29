using MediatR;
using Microsoft.AspNetCore.Mvc;
using Movies.Application.Command;
using Movies.Application.Queries;
using Movies.Application.Responses;

namespace Movies.API.Controllers
{
    public class MovieController : ApiController
    {
        private readonly IMediator _mediator;

        public MovieController(IMediator mediator)
        {
            _mediator = mediator;
        }
        //[HttpGet("director/{directorName}"), ProducesResponseType(StatusCodes.Status200OK)]
        //public async Task<ActionResult<IEnumerable<MovieRespones>>> GetMoviesByDirectorName(string directorName)
        //{
        //    var query = new GetMoviesByDirectorNameQuery(directorName);
        //    var movies = await _mediator.Send(query);
        //    return Ok(movies);
        //}
        [HttpPost, ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<MovieRespones>> CreateMovie([FromBody] CreateMovieComand command)
        {
            var movie = await _mediator.Send(command);
            return Ok(movie);
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MovieRespones>>> GetMoviesByDirectorName(string directorName)
        {
            var query = new GetMoviesByDirectorNameQuery(directorName);
            var movies = await _mediator.Send(query);
            return Ok(movies);
        }
    }
}
