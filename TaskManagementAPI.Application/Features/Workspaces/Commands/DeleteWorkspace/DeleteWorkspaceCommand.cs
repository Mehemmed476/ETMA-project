using MediatR;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.DeleteWorkspace;

public record DeleteWorkspaceCommand(Guid Id) : IRequest<bool>;