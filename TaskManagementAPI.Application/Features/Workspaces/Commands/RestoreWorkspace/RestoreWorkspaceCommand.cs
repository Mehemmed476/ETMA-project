using MediatR;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.RestoreWorkspace;

public record RestoreWorkspaceCommand(Guid Id) : IRequest<bool>;