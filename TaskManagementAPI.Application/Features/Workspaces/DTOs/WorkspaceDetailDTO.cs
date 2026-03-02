using TaskManagementAPI.Domain.Entities;

namespace TaskManagementAPI.Application.Features.Workspaces.DTOs;

public class WorkspaceDetailDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public bool IsDeleted { get; set; }
    
    public Guid OwnerId { get; set; }
    public string OwnerFullName { get; set; }
    
    public ICollection<WorkspaceProjectDTO> Projects { get; set; } = new List<WorkspaceProjectDTO>();
}