using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.UpdateWorkspace;

public class UpdateWorkspaceCommandValidator : AbstractValidator<UpdateWorkspaceCommand>
{
    public UpdateWorkspaceCommandValidator()
    {
        RuleFor(w => w.Id)
            .NotEmpty().WithMessage("Id cannot be empty");
        
        RuleFor(w => w.Title)
            .NotEmpty().WithMessage("Title cannot be empty")
            .NotNull().WithMessage("Title cannot be null")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters");
    }
}