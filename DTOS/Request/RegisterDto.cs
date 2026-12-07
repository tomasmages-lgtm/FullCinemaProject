using System.ComponentModel.DataAnnotations;

namespace CinemaWebApplication.DTOS.Request
{
    public class RegisterDto
    {
        // ByDefault -> Required Attribute is False for all properties in DTOs but we can add Required Attribute to make it true
        [Required]
        public string FirstName { set; get; }
        
        [Required]
        public string LastName { set; get; }
        [DataType(DataType.EmailAddress)]
        [Required]
        public string Email { set; get; }
        [Required]
        public string Password { set; get; }
        [Compare(nameof(Password))]
        public string ConfirmPassword { set; get; }
    }
}
