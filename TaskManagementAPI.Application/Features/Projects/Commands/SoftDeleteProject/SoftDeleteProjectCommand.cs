using MediatR;

namespace TaskManagementAPI.Application.Features.Projects.Commands.SoftDeleteProject;

public record SoftDeleteProjectCommand(Guid Id) : IRequest<bool>;