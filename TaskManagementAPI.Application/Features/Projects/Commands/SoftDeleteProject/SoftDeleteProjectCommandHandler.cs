using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.SoftDeleteProject;

public class SoftDeleteProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<SoftDeleteProjectCommand, bool>
{
    public async Task<bool> Handle(SoftDeleteProjectCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");
        
        var project = await unitOfWork.ProjectRead.GetSingleAsync(
            p => p.Id == request.Id && !p.IsDeleted, 
            true, 
            cancellationToken,
            p => p.Workspace);
        
        if (project == null)
            throw new NotFoundException("Project not found.");
        
        if (project.Workspace == null)
            throw new NotFoundException("Workspace not found.");
        
        if (project.Workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access denied.");

        if (project.Status == ProjectStatus.Completed)
            throw new BadRequestException("Project is completed.");
        
        project.IsDeleted = true;
        
        var result = unitOfWork.ProjectWrite.Update(project);
        
        if(!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return result;
    }
}