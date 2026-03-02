using MediatR;
using TaskManagementAPI.Application.Common.Extensions;
using TaskManagementAPI.Application.Common.Models;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Features.Workspaces.DTOs;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspacesByUserId;

public class GetWorkspacesByUserIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<GetWorkspacesByUserIdQuery, PagedResult<WorkspaceDTO>>
{
    public async Task<PagedResult<WorkspaceDTO>> Handle(GetWorkspacesByUserIdQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");
        
        if (request.UserId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access denied");

        var workspaces = unitOfWork.WorkspaceRead
            .GetWhere(w =>
                    w.OwnerId == request.UserId &&
                    !w.IsDeleted,
                false)
            .Select(w => new WorkspaceDTO()
            {
                Id = w.Id,
                Title = w.Title,
                IsDeleted = w.IsDeleted,
                OwnerId = w.OwnerId,
            })
            .ToPagedResult(request.PageNumber, request.PageSize);

        await Task.CompletedTask;
        
        return workspaces;
    }
}