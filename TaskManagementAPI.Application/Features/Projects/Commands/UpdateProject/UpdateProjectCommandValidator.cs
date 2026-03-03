using FluentValidation;

namespace TaskManagementAPI.Application.Features.Projects.Commands.UpdateProject;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(request => request.Id)
            .NotEmpty().WithMessage("Workspace is required.");
        
        RuleFor(request => request.Title)
            .NotEmpty().NotNull().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");
        
        RuleFor(request => request.Description)
            .NotEmpty().NotNull().WithMessage("Description is required.")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");

        RuleFor(request => request.Priority)
            .NotEmpty().NotNull().WithMessage("Priority is required.")
            .IsInEnum().WithMessage("This data is invalid.");
        
        RuleFor(request => request.ProjectStatus)
            .NotEmpty().NotNull().WithMessage("ProjectStatus is required.")
            .IsInEnum().WithMessage("This data is invalid.");

        RuleFor(request => request.WorkspaceId)
            .NotEmpty().WithMessage("Workspace is required.");
    }
}