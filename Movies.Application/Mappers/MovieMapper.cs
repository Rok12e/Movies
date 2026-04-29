using AutoMapper;

namespace Movies.Application.Mappers
{
    public class MovieMapper
    {
        private static readonly Lazy<IMapper> _mapper = new (() =>
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.ShouldMapProperty = p => p.GetMethod.IsPublic || p.GetMethod.IsAssembly;
                cfg.AddProfile<MovieMapperProfile>();
            });
            return config.CreateMapper();
        });
        public static IMapper Mapper => _mapper.Value;
    }
}
