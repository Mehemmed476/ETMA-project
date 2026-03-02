using TaskManagementAPI.Domain.Entities;

namespace TaskManagementAPI.Domain.Common;

public interface ITenantEntity
{
    public Guid WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; }
}