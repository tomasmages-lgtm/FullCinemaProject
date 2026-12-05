namespace CinemaWebAppliation.Models
{
    public class BookingSeat
    {
        public int Id { set; get; }
        public int BookingId { set; get; }
        public Booking Booking { set; get; }
        public int ShowTimeSeatId { set; get; }
        public ShowTimeSeat ShowTimeSeat { set; get; }
        public decimal Price { set; get;  }

    }
}
