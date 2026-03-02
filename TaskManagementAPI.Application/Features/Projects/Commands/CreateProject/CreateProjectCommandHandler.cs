using MediatR;
using TaskManagementAPI.Application.Exceptions;
using TaskManagementAPI.Application.Interfaces;
using TaskManagementAPI.Application.Interfaces.Services;
using TaskManagementAPI.Domain.Entities;
using TaskManagementAPI.Domain.Enums;

namespace TaskManagementAPI.Application.Features.Projects.Commands.CreateProject;

public class CreateProjectCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser) 
    : IRequestHandler<CreateProjectCommand, Guid>
{
    public async Task<Guid> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedException("User not logged in");
        
        var workspace = await unitOfWork.WorkspaceRead.GetByIdAsync(request.WorkspaceId, false, cancellationToken);
        
        if (workspace == null)
            throw new NotFoundException("Workspace not found.");

        if (workspace.OwnerId != currentUser.UserId && currentUser.Role != UserRole.Admin)
            throw new UnauthorizedException("Access denied.");

        var project = new Project()
        {
            Title = request.Title,
            Description = request.Description,
            Status = request.ProjectStatus,
            Priority = request.Priority,
            WorkspaceId = request.WorkspaceId
        };
        
        var result = await unitOfWork.ProjectWrite.AddAsync(project, cancellationToken);
        
        if(!result)
            throw new BadRequestException("Something went wrong");
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return project.Id;
    }
}