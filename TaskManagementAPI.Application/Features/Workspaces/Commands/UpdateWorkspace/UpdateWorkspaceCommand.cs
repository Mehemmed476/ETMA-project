using MediatR;
using TaskManagementAPI.Domain.Entities;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.UpdateWorkspace;

public record UpdateWorkspaceCommand(Guid Id, string Title) : IRequest<Guid>;
