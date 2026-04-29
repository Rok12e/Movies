using MediatR;
using Moveis.Core.Entities;
using Movies.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Application.Queries
{
    public class GetMoviesByDirectorNameQuery : IRequest<IEnumerable<MovieRespones>>
    {
        public string DirectorName { get; set; }
        public GetMoviesByDirectorNameQuery(string directorName)
        {
            DirectorName = directorName;
        }
    }
}
