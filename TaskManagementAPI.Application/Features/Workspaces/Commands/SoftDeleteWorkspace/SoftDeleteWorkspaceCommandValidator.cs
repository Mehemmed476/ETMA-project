using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.SoftDeleteWorkspace;

public class SoftDeleteWorkspaceCommandValidator : AbstractValidator<SoftDeleteWorkspaceCommand>
{
    public SoftDeleteWorkspaceCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage("Id cannot be empty");
    }
}