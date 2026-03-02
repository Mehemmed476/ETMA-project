using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.SoftDeleteWorkspace;

public class SoftDeleteWorkspaceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<SoftDeleteWorkspaceCommand, bool>
{
    public async Task<bool> Handle(SoftDeleteWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = await unitOfWork.WorkspaceRead.GetSingleAsync(w => 
            w.Id == request.Id && 
            !w.IsDeleted, 
            true,
            cancellationToken);
        
        if (workspace == null) throw new NotFoundException($"Workspace with id {request.Id} not found");

        if (workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException($"Current user has not access to update workspace with id {request.Id}");
        
        workspace.IsDeleted = true;

        unitOfWork.WorkspaceWrite.Update(workspace);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}