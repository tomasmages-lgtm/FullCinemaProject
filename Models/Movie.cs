using CinemaWebAppliation.Enums;

namespace CinemaWebAppliation.Models
{
    public class Movie
    {
        public int Id { set; get; }

        public string Name { set; get; }

        public string Description { set; get; }

        public int Duration { set; get; } 

        public DateOnly ReleaseDate { set; get; } 

        public string Language { set; get; }

        public string Poster { set; get; }

        public string Trailer { set; get; }

        public MovieState State { set; get; }
    }
}
