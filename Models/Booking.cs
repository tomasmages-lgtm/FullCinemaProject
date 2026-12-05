using CinemaWebAppliation.Enums;
using Microsoft.AspNetCore.Identity;

namespace CinemaWebAppliation.Models
{
    public class Booking
    {
        public int Id { set; get; }

        public string UserId { set; get; }
        public ApplicationUser User { set; get; }
        public int ShowTimeId { set; get; }

        public ShowTime ShowTime { set; get; }
        public DateTime BookingDate { set; get; }


        public DateTime ExpiresAt { set; get; }
        public decimal TotalAmount { set; get; }

        public BookingStatus Status { set; get; }

    }
}
