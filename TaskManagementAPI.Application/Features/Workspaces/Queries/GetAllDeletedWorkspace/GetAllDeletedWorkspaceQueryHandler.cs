using MediatR;
using TaskManagementAPI.Application.Common.Extensions;
using TaskManagementAPI.Application.Common.Models;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Features.Workspaces.DTOs;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetAllDeletedWorkspace;

public class GetAllDeletedWorkspaceQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<GetAllDeletedWorkspaceQuery, PagedResult<WorkspaceDTO>>
{
    public async Task<PagedResult<WorkspaceDTO>> Handle(GetAllDeletedWorkspaceQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");

        var workspaces = unitOfWork.WorkspaceRead
            .GetWhere(
                workspace => workspace.OwnerId == currentUser.UserId && workspace.IsDeleted,
                false
            )
            .Select(workspace => new WorkspaceDTO()
            {
                Id = workspace.Id,
                Title = workspace.Title,
                OwnerId = workspace.OwnerId,
                IsDeleted = workspace.IsDeleted,
            })
            .ToPagedResult(request.PageNumber, request.PageSize);

        await Task.CompletedTask;

        return workspaces;
    }
}