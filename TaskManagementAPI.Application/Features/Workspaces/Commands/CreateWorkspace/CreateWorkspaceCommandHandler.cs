using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Entities;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.CreateWorkspace;

public class CreateWorkspaceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    : IRequestHandler<CreateWorkspaceCommand, Guid>
{
    
    public async Task<Guid> Handle(CreateWorkspaceCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");
        
        var workspace = new Workspace
        {
            Title = request.Title,
            OwnerId = request.OwnerId,
            CreatedBy = currentUser.UserId,
        };
        
        var result = await unitOfWork.WorkspaceWrite.AddAsync(workspace, cancellationToken);
        
        if(!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return workspace.Id;
    }
}