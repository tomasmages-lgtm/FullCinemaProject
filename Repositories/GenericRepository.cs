using CinemaWebApplication.DataAccess;
using CinemaWebApplication.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace CinemaWebApplication.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _Context;
        protected DbSet<T> _dbset; // Dbset<T> this T must be a Reference Type 

        public GenericRepository(ApplicationDbContext context)
        {
            _Context = context;
            _dbset = _Context.Set<T>(); // _Context.set<T> -> return a Dbset from this entity 
        }

        public async Task AddAsync(T entity)
        {
            await _dbset.AddAsync(entity);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbset.ToListAsync();
        }

        public async Task<T?> GetOneByIdAsync(int id)
        {
            return await _dbset.FindAsync(id);
        }
        public Task SaveChangesAsync()
        {
            throw new NotImplementedException();
        }

        public void Update(T entity)
        {
            _dbset.Update(entity);
        }

        public void Remove(T entity)
        {
            _dbset.Remove(entity);
        }
    }
}
