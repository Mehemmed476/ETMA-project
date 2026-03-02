using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspaceById;

public class GetWorkspaceByIdQueryValidator : AbstractValidator<GetWorkspaceByIdQuery>
{
    public GetWorkspaceByIdQueryValidator()
    {
        RuleFor(q => q.Id)
            .NotEmpty().WithMessage("Id cannot be empty");
    }
}