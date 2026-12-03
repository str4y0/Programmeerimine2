using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class TournamentDetailsQueryValidator : AbstractValidator<TournamentDetailsQuery>
    {
        public TournamentDetailsQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(1).WithMessage("Id must be greater than or equal to 1.");
        }
    }
}
