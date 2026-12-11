using System.ComponentModel.DataAnnotations;

namespace CinemaWebApplication.DTOS.Request
{
    public class ForgetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { set; get; }
    }
}
