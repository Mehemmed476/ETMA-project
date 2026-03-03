using MediatR;

namespace TaskManagementAPI.Application.Features.Projects.Commands.RestoreProject;

public record RestoreProjectCommand(Guid Id) : IRequest<bool>;
