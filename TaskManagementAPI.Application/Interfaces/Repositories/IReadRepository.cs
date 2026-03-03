using System.Linq.Expressions;
using TaskManagementAPI.Domain.Common;

namespace TaskManagementAPI.Application.Interfaces.Repositories;

public interface IReadRepository<T> : IRepository<T> where T : BaseEntity
{
    IQueryable<T> GetWhere(
        Expression<Func<T, bool>> method, 
        bool isTracking = true, 
        params Expression<Func<T, object?>>[] includeProperties);
    
    Task<T> GetSingleAsync(
        Expression<Func<T, bool>> method, 
        bool isTracking = true,
        CancellationToken cancellationToken = default, 
        params Expression<Func<T, object?>>[] includeProperties);
    
    Task<T> GetByIdAsync(
        Guid id, 
        bool isTracking = true,
        CancellationToken cancellationToken = default, 
        params Expression<Func<T, object?>>[] includeProperties);
    
    Task<bool> AnyAsync(
        Expression<Func<T, bool>> method, 
        bool isTracking = true,
        CancellationToken cancellationToken = default);
    
    Task<int> CountAsync(
        Expression<Func<T, bool>>? method, 
        bool isTracking = true,
        CancellationToken cancellationToken = default);
}