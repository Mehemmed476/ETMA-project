using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.RestoreWorkspace;

public class RestoreWorkspaceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<RestoreWorkspaceCommand, bool>
{
    public async Task<bool> Handle(RestoreWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = await unitOfWork.WorkspaceRead.GetSingleAsync(w => 
            w.Id == request.Id && 
            w.IsDeleted, 
            true, 
            cancellationToken);
        
        if (workspace == null) throw new NotFoundException($"Workspace with id {request.Id} not found");

        if (workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException($"Current user has not access to update workspace with id {request.Id}");
        
        workspace.IsDeleted = false;

        unitOfWork.WorkspaceWrite.Update(workspace);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}