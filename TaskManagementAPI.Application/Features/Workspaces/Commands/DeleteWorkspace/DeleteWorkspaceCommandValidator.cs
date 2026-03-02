using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.DeleteWorkspace;

public class DeleteWorkspaceCommandValidator : AbstractValidator<DeleteWorkspaceCommand>
{
    public DeleteWorkspaceCommandValidator()
    {
        RuleFor(c => c.Id)
            .NotEmpty().WithMessage("Id cannot be empty");
    }
}