using TaskManagementAPI.Domain.Common;

namespace TaskManagementAPI.Application.Interfaces.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    IQueryable<T> GetAllAsQueryable();
}