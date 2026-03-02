using MediatR;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Title, 
    string Description, 
    Priority Priority, 
    ProjectStatus ProjectStatus,
    Guid WorkspaceId) 
    : IRequest<Guid>;