using System.ComponentModel.DataAnnotations;

namespace CinemaWebApplication.Settings
{
    public class EmailSettings
    {
        [Required]
        public string Host { set; get; }
        [Required]
        public int Port { set; get; }
        [Required]

        public string Email { set; get; }
        [Required]
        public string AppPassword { set; get; }
    }
}
