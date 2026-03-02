using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.DTOs;

public class WorkspaceProjectDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public ProjectStatus Status { get; set; }
}