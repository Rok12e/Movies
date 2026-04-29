using Movies.Core.Entities.Base;

namespace Moveis.Core.Entities
{
    public class Movie:Entity
    {
    //    public int Id { get; set; }
        public string MovieName { get; set; }
        public string DirectorName { get; set; }
        public string ReleaseYear { get; set; }

    }
}
