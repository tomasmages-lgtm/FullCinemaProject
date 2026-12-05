using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace CinemaWebAppliation.Models
{
    public class Person
    {
        public int Id { set; get; }

        public string FullName  { set; get; }

        public string? Image { set; get; } // Optional For admin to add image for person 
    }
}
