using MediatR;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.SoftDeleteWorkspace;

public record SoftDeleteWorkspaceCommand(Guid Id) : IRequest<bool>;