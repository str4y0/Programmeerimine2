using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPredictionCommandValidator : AbstractValidator<ChangeMyPredictionCommand>
    {
        public ChangeMyPredictionCommandValidator()
        {
            RuleFor(x => x.PredictionId)
                .GreaterThanOrEqualTo(1).WithMessage("PredictionId must be greater than or equal to 1.");

            // Väravad on täisarvud vahemikus 0..99
            RuleFor(x => x.HomeTeamGoals)
                .InclusiveBetween(0, 99).WithMessage("HomeTeamGoals must be between 0 and 99.");

            RuleFor(x => x.AwayTeamGoals)
                .InclusiveBetween(0, 99).WithMessage("AwayTeamGoals must be between 0 and 99.");
        }
    }
}
