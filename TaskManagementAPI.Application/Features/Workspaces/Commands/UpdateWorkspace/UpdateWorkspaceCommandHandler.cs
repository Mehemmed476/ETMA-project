using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Entities;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.UpdateWorkspace;

public class UpdateWorkspaceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<UpdateWorkspaceCommand, Guid>
{
    public async Task<Guid> Handle(UpdateWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = await unitOfWork.WorkspaceRead.GetByIdAsync(
            request.Id, 
            true, 
            cancellationToken);
        
        if (workspace == null) throw new NotFoundException($"Workspace with id {request.Id} not found");
        
        if (workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin) 
            throw new UnauthorizedException($"Current user has not access to update workspace with id {request.Id}");

        workspace.Title = request.Title;
        
        var result = unitOfWork.WorkspaceWrite.Update(workspace);
        
        if (!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return workspace.Id;
    }
}