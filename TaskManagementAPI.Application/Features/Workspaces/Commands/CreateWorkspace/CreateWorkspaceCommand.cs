using MediatR;
using TaskManagementAPI.Domain.Entities;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.CreateWorkspace;

public record CreateWorkspaceCommand(string Title, Guid OwnerId) : IRequest<Guid>;