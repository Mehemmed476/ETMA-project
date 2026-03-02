using MediatR;
using TaskManagementAPI.Application.Common.Models;
using TaskManagementAPI.Application.Features.Workspaces.DTOs;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetAllWorkspace;

public record GetAllWorkspacesQuery(int PageNumber = 1, int PageSize = 10) : IRequest<PagedResult<WorkspaceDTO>>;
