using TaskManagementAPI.Domain.Common;

namespace TaskManagementAPI.Application.Interfaces.Repositories;

public interface IWriteRepository<T> : IRepository<T> where T : BaseEntity
{
    Task<bool> AddAsync(T entity, CancellationToken cancellationToken);
    Task<bool> AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken);
    
    bool Update(T entity);
    
    bool Delete(T entity);
    bool DeleteRange(IEnumerable<T> entities);
    
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}