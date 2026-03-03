using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Entities;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<UpdateProjectCommand, Guid>
{
    public async Task<Guid> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");

        var project = await unitOfWork.ProjectRead.GetByIdAsync(
            request.Id, 
            true, 
            cancellationToken,
            p => p.Workspace);
        
        if (project == null)
            throw new NotFoundException("Project not found.");
        
        if (project.Workspace == null)
            throw new NotFoundException("Workspace not found.");
        
        if (project.Workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access denied.");
        
        project.Title = request.Title;
        project.Description = request.Description;
        project.Priority = request.Priority;
        project.Status = request.ProjectStatus;
        
        var result = unitOfWork.ProjectWrite.Update(project);
        
        if(!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return project.Id;
    }
}