using CinemaWebAppliation.Models;
using CinemaWebApplication.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApplication.DataAccess
{
    public class ApplicationDbContext :IdentityDbContext<ApplicationUser>
    {
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Cinema> Cinemas { get; set; }
        public DbSet<CinemaBranch> CinemaBranches { get; set; }

        public DbSet<Person> Persons { get; set; }

        public DbSet<MoviePerson> MoviePersons { get; set; }

        public DbSet<Movie> Movies { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<MovieGenre> MovieGenres { get; set; }

        public DbSet<Hall> Halls { get; set; }

        public DbSet<Seat> Seats { get; set; }

        public DbSet<ShowTime> ShowTimes { get; set; }
        public DbSet<ShowTimeSeat> ShowTimeSeats { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        public DbSet<BookingSeat> BookingSeats { get; set; }
        public DbSet<Payment> Payments { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);   // required for Identity tables

            // ───────── Cinema ─────────
            modelBuilder.Entity<Cinema>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
            });

            // ───────── CinemaBranch ─────────
            modelBuilder.Entity<CinemaBranch>(e =>
            {
                e.HasIndex(x => new { x.CinemaId, x.Name }).IsUnique();

                e.HasOne(x => x.Cinema).WithMany()
                .HasForeignKey(x => x.CinemaId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            // ───────── Hall ─────────
            modelBuilder.Entity<Hall>(e =>
            {
                e.HasIndex(x => new { x.CinemaBranchId, x.Name }).IsUnique();

                e.HasOne(x => x.CinemaBranch).WithMany()
                .HasForeignKey(x => x.CinemaBranchId)
                .OnDelete(DeleteBehavior.Restrict);
            });

            // ───────── Seat ─────────
            modelBuilder.Entity<Seat>(e =>
            {
                e.HasIndex(x => new { x.HallId, x.RowLabel, x.SeatNumber }).IsUnique();

                // seats belong to the hall: deleting a hall deletes its seats
                e.HasOne(x => x.Hall).WithMany()
                .HasForeignKey(x => x.HallId)
                .OnDelete(DeleteBehavior.Cascade);

                e.ToTable(t => t.HasCheckConstraint("CK_Seat_SeatNumber", "[SeatNumber] > 0"));
            });

            // ───────── Genre ─────────
            modelBuilder.Entity<Genre>(e =>
            {
                e.HasIndex(x => x.Name).IsUnique();
            });

            // ───────── Movie ─────────
            modelBuilder.Entity<Movie>(e =>
            {
                e.HasIndex(x => new { x.Name, x.ReleaseDate }).IsUnique();

                e.ToTable(t => t.HasCheckConstraint("CK_Movie_Duration", "[Duration] > 0"));
            });

            // ───────── MovieGenre (many-to-many) ─────────
            modelBuilder.Entity<MovieGenre>(e =>
            {
                e.HasOne(x => x.Movie).WithMany()
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Genre).WithMany()
                .HasForeignKey(x => x.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            // ───────── MoviePerson (many-to-many) ─────────
            modelBuilder.Entity<MoviePerson>(e =>
            {
                e.HasOne(x => x.Movie).WithMany()
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Person).WithMany()
                .HasForeignKey(x => x.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
            });

            // ───────── ShowTime ─────────
            modelBuilder.Entity<ShowTime>(e =>
            {
                e.HasIndex(x => new { x.HallId, x.StartDate });   // fast overlap checks

                e.HasOne(x => x.Movie).WithMany()
                .HasForeignKey(x => x.MovieId)
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Hall).WithMany()
                .HasForeignKey(x => x.HallId)
                .OnDelete(DeleteBehavior.Restrict);

                e.ToTable(t => t.HasCheckConstraint("CK_ShowTime_Dates", "[EndDate] > [StartDate]"));
            });

            // ───────── ShowTimeSeat ─────────
            modelBuilder.Entity<ShowTimeSeat>(e =>
            {
                // ShowTimeId + SeatId unique together (same seat once per showtime)
                e.HasIndex(x => new { x.ShowTimeId, x.SeatId }).IsUnique();

                // Restrict on both FKs -> avoids "multiple cascade paths"
                e.HasOne(x => x.ShowTime).WithMany()
                .HasForeignKey(x => x.ShowTimeId)
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Seat).WithMany()
                .HasForeignKey(x => x.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

                e.Property(x => x.Price).HasPrecision(10, 2);

                e.ToTable(t => t.HasCheckConstraint("CK_ShowTimeSeat_Price", "[Price] >= 0"));
            });

            // ───────── Booking ─────────
            modelBuilder.Entity<Booking>(e =>
            {
                e.HasIndex(x => new { x.Status, x.ExpiresAt });   // for the "expire old bookings" job

                e.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.ShowTime).WithMany()
                .HasForeignKey(x => x.ShowTimeId)
                .OnDelete(DeleteBehavior.Restrict);

                e.Property(x => x.TotalAmount).HasPrecision(10, 2);

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Booking_Expires", "[ExpiresAt] > [BookingDate]");
                    t.HasCheckConstraint("CK_Booking_Total", "[TotalAmount] >= 0");
                });
            });

            // ───────── BookingSeat ─────────
            modelBuilder.Entity<BookingSeat>(e =>
            {
                // a showtime seat can belong to only one booking row
                e.HasIndex(x => x.ShowTimeSeatId).IsUnique();

                // the only Cascade here: deleting a booking deletes its seats
                e.HasOne(x => x.Booking).WithMany()
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.ShowTimeSeat).WithMany()
                .HasForeignKey(x => x.ShowTimeSeatId)
                .OnDelete(DeleteBehavior.Restrict);

                e.Property(x => x.Price).HasPrecision(10, 2);

                e.ToTable(t => t.HasCheckConstraint("CK_BookingSeat_Price", "[Price] >= 0"));
            });

            // ───────── Payment ─────────
            modelBuilder.Entity<Payment>(e =>
            {
                e.HasOne(x => x.Booking).WithMany()
                .HasForeignKey(x => x.BookingId)
                .OnDelete(DeleteBehavior.Restrict);   // keep payment records

                e.Property(x => x.Amount).HasPrecision(10, 2);

                e.ToTable(t => t.HasCheckConstraint("CK_Payment_Amount", "[Amount] > 0"));
            });

            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.Property(x => x.HashRefreshToken)
                    .HasMaxLength(100);

                entity.HasIndex(x => x.HashRefreshToken)
                    .IsUnique();
            });
        }
    }

}
