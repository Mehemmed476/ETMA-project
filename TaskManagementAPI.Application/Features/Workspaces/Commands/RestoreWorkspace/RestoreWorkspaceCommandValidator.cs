using System.Data;
using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Commands.RestoreWorkspace;

public class RestoreWorkspaceCommandValidator : AbstractValidator<RestoreWorkspaceCommand>
{
    public RestoreWorkspaceCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotEmpty().WithMessage("Id cannot be empty");
    }
}