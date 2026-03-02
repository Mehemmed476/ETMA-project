using TaskManagementAPI.Domain.Common;

namespace TaskManagementAPI.Domain.Entities;

public class Workspace : AuditableEntity
{
    public string Title { get; set; } = String.Empty;

    public Guid OwnerId { get; set; }
    public AppUser? Owner { get; set; }
    
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}