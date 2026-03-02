using TaskManagementAPI.Domain.Common;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Domain.Entities;

public class Project : AuditableEntity, ITenantEntity
{
    public Guid WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; }

    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public Priority Priority { get; set; } = Priority.Normal;
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    
    public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}