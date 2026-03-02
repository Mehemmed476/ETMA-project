using TaskManagementAPI.Application.Interfaces.Repositories;
using TaskManagementAPI.Domain.Common;

namespace TaskManagementAPI.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IWorkspaceReadRepository WorkspaceRead { get; }
    IWorkspaceWriteRepository WorkspaceWrite { get; }
    
    IProjectReadRepository ProjectRead { get; }
    IProjectWriteRepository ProjectWrite { get; }
    
    IProjectTaskReadRepository ProjectTaskRead { get; }
    IProjectTaskWriteRepository ProjectTaskWrite { get; }

    TRepository GetRepository<TRepository>() where TRepository : class;
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    int SaveChanges();
}