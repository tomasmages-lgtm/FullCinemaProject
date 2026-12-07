using CinemaWebAppliation.Models;

namespace CinemaWebApplication.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateJWTToken(ApplicationUser user);
    }
}
