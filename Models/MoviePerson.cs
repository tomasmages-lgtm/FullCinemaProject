using Microsoft.EntityFrameworkCore;

namespace CinemaWebAppliation.Models
{
    [PrimaryKey (nameof(MovieId),nameof(PersonId))]
    public class MoviePerson
    {
        public int MovieId { set; get; }   // Many To Many RelationShip (Two Foreign Keys --> Primary Key)
                                            // Foreign Keys By Name Convention

        public int PersonId { set; get; }

        public string Role { set; get; }

        public Movie Movie { set; get; } // Navigation Property

        public Person Person { set; get;  } // Navigation Property
    }
}
