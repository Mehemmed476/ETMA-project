using FluentValidation;

namespace TaskManagementAPI.Application.Features.Projects.Commands.RestoreProject;

public class RestoreProjectCommandValidator : AbstractValidator<RestoreProjectCommand>
{
    public RestoreProjectCommandValidator()
    {
        RuleFor(p => p.Id)
            .NotEmpty().WithMessage("Project Id is required.");
    }
}