using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class UpcomingMatchesQueryValidator : AbstractValidator<UpcomingMatchesQuery>
    {
        public UpcomingMatchesQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize must be greater than or equal to 1.")
                .LessThanOrEqualTo(100).WithMessage("PageSize must not exceed 100.");

            RuleFor(x => x.TournamentId)
                .GreaterThanOrEqualTo(1).WithMessage("TournamentId must be greater than or equal to 1.")
                .When(x => x.TournamentId.HasValue);

            RuleFor(x => x.TeamName)
                .MaximumLength(100).WithMessage("TeamName must not exceed 100 characters.");
        }
    }
}
