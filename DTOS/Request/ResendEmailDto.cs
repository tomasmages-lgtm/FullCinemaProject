using System.ComponentModel.DataAnnotations;

namespace CinemaWebApplication.DTOS.Request
{
    public class ResendConfirmationEmailDto
    {
        [Required]
        [EmailAddress]
        public string Email { set; get; }
    }
}
