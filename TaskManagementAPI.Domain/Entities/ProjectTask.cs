using TaskManagementAPI.Domain.Common;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Domain.Entities;

public class ProjectTask : AuditableEntity, ITenantEntity
{
    public Guid WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; }
    
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    
    public Guid? AssigneeId { get; set; }
    public AppUser? Assignee { get; set; }
    
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public Priority Priority { get; set; } = Priority.Normal;
    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Active;
}