using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CinemaWebAppliation.Models
{
    [PrimaryKey (nameof(MovieId),nameof(GenreId))]
    public class MovieGenre
    {
        public int MovieId { set; get; }// Many To Many RelationShip (Two Foreign Keys --> Primary Key)
                                        // Foreign Keys By Name Convention
        public int GenreId { set; get; }


        public Movie Movie { set; get; } // navigation property

        public Genre Genre { set; get; } // navigatoion Property
    }
}
