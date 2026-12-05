using CinemaWebAppliation.Enums;

namespace CinemaWebAppliation.Models
{
    public class Seat
    {
        public int Id { set; get; }
        public string RowLabel { set; get; }

        public int SeatNumber { set; get; }

        public SeatType SeatType { set; get;}

        public bool IsActive { set; get; } // for matrix and check if this seat is active or not 

        public int HallId { set; get; } // Foreign Key Bu Name Convention

        public Hall Hall { set; get; } // navigation property

    }
}
