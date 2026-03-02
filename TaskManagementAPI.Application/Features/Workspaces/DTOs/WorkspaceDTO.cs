using TaskManagementAPI.Domain.Entities;

namespace TaskManagementAPI.Application.Features.Workspaces.DTOs;

public record WorkspaceDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public bool IsDeleted { get; set; }
    
    public Guid OwnerId { get; set; }
    public AppUser? Owner { get; set; }
}