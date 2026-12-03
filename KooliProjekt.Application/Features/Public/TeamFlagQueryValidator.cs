using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class TeamFlagQueryValidator : AbstractValidator<TeamFlagQuery>
    {
        public TeamFlagQueryValidator()
        {
            RuleFor(x => x.TeamId)
                .GreaterThanOrEqualTo(1).WithMessage("TeamId must be greater than or equal to 1.");
        }
    }
}
