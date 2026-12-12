namespace CinemaWebApplication.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync(CancellationToken cancellationToken=default);
    }
}
