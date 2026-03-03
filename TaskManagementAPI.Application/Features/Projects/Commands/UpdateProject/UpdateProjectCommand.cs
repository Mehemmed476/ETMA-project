using MediatR;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(
    Guid Id,
    string Title, 
    string Description, 
    Priority Priority, 
    ProjectStatus ProjectStatus,
    Guid WorkspaceId)
    : IRequest<Guid>;
