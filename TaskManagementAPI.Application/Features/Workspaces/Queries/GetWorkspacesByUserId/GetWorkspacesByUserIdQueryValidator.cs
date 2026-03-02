using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspacesByUserId;

public class GetWorkspacesByUserIdQueryValidator : AbstractValidator<GetWorkspacesByUserIdQuery>
{
    public GetWorkspacesByUserIdQueryValidator()
    {
        RuleFor(q => q.UserId)
            .NotEmpty().WithMessage("UserId is required");
    }
}