using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<DeleteProjectCommand, bool>
{
    public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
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
        
        if (currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access denied.");
        
        var result = unitOfWork.ProjectWrite.Delete(project);
        
        if(!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return result;
    }
}