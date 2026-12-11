namespace CinemaWebApplication.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T :class
    {
        Task<T> GetOneByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);

        Task SaveChangesAsync();
        void Update(T entity);
        void Remove(T entity);

    }
}
