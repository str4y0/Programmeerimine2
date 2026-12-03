using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class MakePredictionCommandValidator : AbstractValidator<MakePredictionCommand>
    {
        public MakePredictionCommandValidator()
        {
            RuleFor(x => x.MatchId)
                .GreaterThanOrEqualTo(1).WithMessage("MatchId must be greater than or equal to 1.");

            // Väravad on täisarvud vahemikus 0..99
            RuleFor(x => x.HomeTeamGoals)
                .InclusiveBetween(0, 99).WithMessage("HomeTeamGoals must be between 0 and 99.");

            RuleFor(x => x.AwayTeamGoals)
                .InclusiveBetween(0, 99).WithMessage("AwayTeamGoals must be between 0 and 99.");
        }
    }
}
