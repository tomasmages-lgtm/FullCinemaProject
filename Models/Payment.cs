using CinemaWebAppliation.Enums;

namespace CinemaWebAppliation.Models
{
    public class Payment
    {
        public int Id { set; get; }

        public int BookingId { set; get; }
        public Booking Booking { set; get; }

        public double Amount { set; get; }

        public PaymentMethod PaymentMethod { set; get; }

        public PaymentStatus Status { set; get; }

        public DateTime PaymentDate { set; get; }
    }
}
