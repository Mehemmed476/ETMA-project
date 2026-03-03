using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.RestoreProject;

public class RestoreProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<RestoreProjectCommand, bool>
{
    public async Task<bool> Handle(RestoreProjectCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");
        
        var project = await unitOfWork.ProjectRead.GetSingleAsync(
            p => p.Id == request.Id && p.IsDeleted, 
            true, 
            cancellationToken,
            p => p.Workspace);
        
        if (project == null)
            throw new NotFoundException("Project not found.");
        
        if (project.Workspace == null)
            throw new NotFoundException("Workspace not found.");
        
        if (project.Workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access denied.");
        
        project.IsDeleted = false;
        
        var result = unitOfWork.ProjectWrite.Update(project);
        
        if(!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return result;
    }
}