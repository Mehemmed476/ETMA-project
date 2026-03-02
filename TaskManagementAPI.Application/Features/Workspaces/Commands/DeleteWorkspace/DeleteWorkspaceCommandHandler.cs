using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.DeleteWorkspace;

public class DeleteWorkspaceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<DeleteWorkspaceCommand, bool>
{
    public async Task<bool> Handle(DeleteWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = await unitOfWork.WorkspaceRead.GetByIdAsync(
            request.Id, 
            false, 
            cancellationToken);
        
        if (workspace == null) throw new NotFoundException($"Workspace with id {request.Id} not found");

        if (currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException($"Current user has not access to update workspace with id {request.Id}");
        
        var result = unitOfWork.WorkspaceWrite.Delete(workspace);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return result;
    }
}