using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Features.Workspaces.DTOs;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspaceByProjectId;

public class GetWorkspaceByProjectIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<GetWorkspaceByProjectIdQuery, WorkspaceDetailDTO>
{
    public async Task<WorkspaceDetailDTO> Handle(GetWorkspaceByProjectIdQuery request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");
        
        var workspace = await unitOfWork.WorkspaceRead.GetSingleAsync(w =>
            w.Projects.Any(p => p.Id == request.ProjectId),
            false,
            cancellationToken,
            w => w.Projects,
            w => w.Owner
        );

        if (workspace == null)
            throw new NotFoundException("Workspace not found");

        if (workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access Denied");

        return new WorkspaceDetailDTO()
        {
            Id = workspace.Id,
            Title = workspace.Title,
            IsDeleted = workspace.IsDeleted,
            OwnerFullName = workspace.Owner?.FirstName +  " " + workspace.Owner?.LastName,
            OwnerId = workspace.OwnerId,
            Projects = workspace.Projects.Select(project => new WorkspaceProjectDTO()
            {
                Id = project.Id,
                Title = project.Title,
                Status = project.Status,
            }).ToList()
        };
    }
}