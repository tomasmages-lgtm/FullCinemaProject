using CinemaWebApplication.DataAccess;
using CinemaWebApplication.Repositories.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace CinemaWebApplication.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CommitAsync(CancellationToken cancellationToken) {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
