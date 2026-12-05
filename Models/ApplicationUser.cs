using Microsoft.AspNetCore.Identity;

namespace CinemaWebAppliation.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { set; get; }
         
        public string LastName { set; get; }
    }
}
