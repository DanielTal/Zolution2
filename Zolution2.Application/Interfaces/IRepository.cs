namespace Zolution2.Application.Interfaces
{
    using Zolution2.Domain.Entities;
    public interface IRepository<T> where T : BaseEntity
    {
        //Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<T>> ListAllAsync(int lastId = 0, CancellationToken cancellationToken = default);
        //Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
        //Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
        //Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
    }
}