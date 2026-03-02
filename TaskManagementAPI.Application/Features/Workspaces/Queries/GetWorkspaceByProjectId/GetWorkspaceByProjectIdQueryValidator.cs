using FluentValidation;

namespace TaskManagementAPI.Application.Features.Workspaces.Queries.GetWorkspaceByProjectId;

public class GetWorkspaceByProjectIdQueryValidator : AbstractValidator<GetWorkspaceByProjectIdQuery>
{
    public GetWorkspaceByProjectIdQueryValidator()
    {
        RuleFor(x => x.ProjectId)
            .NotNull().NotEmpty().WithMessage("Project Id is required.");
    }
}