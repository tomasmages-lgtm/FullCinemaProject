using System.ComponentModel.DataAnnotations;

namespace CinemaWebApplication.DTOS.Request
{
    public class LoginDto
    {
        [EmailAddress]
        public string Email { set; get; }
        public string Password { set; get; }
    }
}
