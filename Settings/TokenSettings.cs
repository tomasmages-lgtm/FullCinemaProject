using System.ComponentModel.DataAnnotations;

namespace CinemaWebApplication.Settings
{
    public class TokenSettings
    {
        [Required]
        public string Issuer { set; get; }
        [Required]
        public string SecretKey { set; get; }
        [Required]
        public int DurationMinutes { set; get; }
    }
}
