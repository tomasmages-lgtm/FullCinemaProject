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

        public async Task AddAsync(T entity,CancellationToken cancellationToken)
        {
            await _dbset.AddAsync(entity, cancellationToken);
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken) // it means this methode will recieve token
                                                                                        // we know it will be came from controller and we do default in interface if we want
                                                                                        // call it without cancelation token (make it default)
        {
            return await _dbset.ToListAsync(cancellationToken); //  تمرير ال token  الي العمليه الفعليه
        }

        public async Task<T?> GetOneByIdAsync(int id,CancellationToken cancellationToken)
        {
            return await _dbset.FindAsync(id, cancellationToken);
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
