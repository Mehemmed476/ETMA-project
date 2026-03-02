using TaskManagementAPI.Application.Common.Models;

namespace TaskManagementAPI.Application.Common.Extensions;

public static class PaginationExtension
{
    public static PagedResult<T> ToPagedResult<T>(this IQueryable<T> query, int pageNumber, int pageSize)
    {
        var count = query.Count(); 
        var items = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(); 
        return new PagedResult<T>(items, count, pageNumber, pageSize);
    }
}