using FluentValidation;

namespace TaskManagementAPI.Application.Features.Projects.Commands.SoftDeleteProject;

public class SoftDeleteProjectCommandValidator : AbstractValidator<SoftDeleteProjectCommand>
{
    public SoftDeleteProjectCommandValidator()
    {
        RuleFor(request => request.Id)
            .NotEmpty().WithMessage("Id cannot be empty");
    }
}