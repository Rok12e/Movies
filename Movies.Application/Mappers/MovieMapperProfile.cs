using AutoMapper;
using Moveis.Core.Entities;
using Movies.Application.Command;
using Movies.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movies.Application.Mappers
{
    public class MovieMapperProfile:Profile
    {
        public MovieMapperProfile()
        {
            CreateMap<Movie,MovieRespones>().ReverseMap();
             CreateMap<CreateMovieComand,Movie>().ReverseMap();
        }
    }
}
