using CinemaWebAppliation.Models;

namespace CinemaWebApplication.Services.Interfaces
{
        public interface IAccessTokenService
        {
            Task<string> GenerateJWTToken(ApplicationUser user);
        }
    
}
