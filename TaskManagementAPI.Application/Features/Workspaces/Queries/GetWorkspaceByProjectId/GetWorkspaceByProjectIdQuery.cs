using MediatR;
using TaskManagementAPI.Application.Features.Workspaces.DTOs;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspaceByProjectId;

public record GetWorkspaceByProjectIdQuery(Guid ProjectId) : IRequest<WorkspaceDetailDTO>;
