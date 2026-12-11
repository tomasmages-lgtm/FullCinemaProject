using CinemaWebAppliation.Models;

namespace CinemaWebApplication.Models
{
    public class RefreshToken
    {
        public int Id { set; get; }

        public string UserId { set; get; }
        public ApplicationUser User { set; get; }

        public string HashRefreshToken { set; get; }

        public DateTime CreatedAt { set; get; }
        public DateTime ExpiresAt { set; get; }

        public DateTime? RevokedAt { set; get; }

        public string ReplacedByTokenHash { set; get; }
    }
}
