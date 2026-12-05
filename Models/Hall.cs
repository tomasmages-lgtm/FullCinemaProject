using CinemaWebAppliation.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaWebAppliation.Models
{
    public class Hall
    {
        public int Id { set; get; }
        public string Name { set; get; }

        public HallType Type { set; get; }

        public int CinemaBranchId { set; get; }  // its foreign key by name convention
        public CinemaBranch CinemaBranch { set; get; } // navigation property

    }
}
