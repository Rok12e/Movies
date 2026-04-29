using MediatR;
using Movies.Application.Responses;

namespace Movies.Application.Command
{
    public class CreateMovieComand:IRequest<MovieRespones>
    {
        public string MovieName { get; set; }
        public string DirectorName { get; set; }
        public string ReleaseYear { get; set; }
    }
}
