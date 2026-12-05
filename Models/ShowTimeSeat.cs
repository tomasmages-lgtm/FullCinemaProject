using CinemaWebAppliation.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaWebAppliation.Models
{
    public class ShowTimeSeat
    {
        public int Id { set; get; } // this is the primary key 
        public int ShowTimeId { set; get; }
        /* both must be unique */
        public int SeatId { set; get; }

        public ShowTimeSeatStatus Status { set; get; }

        public decimal Price  { set; get; }
        public ShowTime ShowTime { set; get; } // Navigation Property
        public Seat Seat { set; get; }  // Navigation Property 
    }
}
