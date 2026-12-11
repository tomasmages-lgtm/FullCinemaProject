using CinemaWebApplication.Models;

namespace CinemaWebApplication.Repositories.Interfaces
{
    public interface IRefreshTokenRepository:IGenericRepository<RefreshToken>
    {
        Task<IEnumerable<RefreshToken>> GetAllActiveTokensByUserIdAsync(string  userId);
        Task<RefreshToken> GetOneByTokenHashAsync(string tokenHash);
        Task RemoveAllUserTokenAsync(string  userId);
    }
}
