using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaWebAppliation.Models
{
    public class CinemaBranch
    {
        public int Id { set; get; }
        public string Name { set; get; }

        public string Address { set; get; }

        public string City { set; get; }

        public string? Phone { set; get; }

        public int CinemaId { set; get; }   //  its foreign key by name convention
        public Cinema Cinema { set; get; } // navigation property
    }
}
