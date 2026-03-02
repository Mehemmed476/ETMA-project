using MediatR;
using TaskManagementAPI.Application.Features.Workspaces.DTOs;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspaceById;

public record GetWorkspaceByIdQuery(Guid Id) : IRequest<WorkspaceDetailDTO>;