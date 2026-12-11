using CinemaWebApplication.DataAccess;
using CinemaWebApplication.Models;
using CinemaWebApplication.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CinemaWebApplication.Repositories
{
    /*
    so this class must implement all contracts for IRefreshToken
    and IRefreshToken Inherit from -> IGeneric
    so this class must implements all these and i didnt implement these common methods again
    so i will use inheritance concept 
    */
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task<IEnumerable<RefreshToken>> GetAllActiveTokensByUserIdAsync(string userId)
        {
            return await base._dbset.Where(r => r.UserId == userId && r.RevokedAt == null && r.ExpiresAt>DateTime.UtcNow).ToListAsync();
        }

        public async Task<RefreshToken> GetOneByTokenHashAsync(string tokenHash)
        {
            return await base._dbset.FirstOrDefaultAsync(r => r.HashRefreshToken == tokenHash);
        }
        public async Task RemoveAllUserTokenAsync(string userId)
        {
            var ActiveTokens =await GetAllActiveTokensByUserIdAsync(userId);
            foreach (var token in ActiveTokens)
            {
                token.RevokedAt = DateTime.UtcNow;
            }
        }
    }
}
