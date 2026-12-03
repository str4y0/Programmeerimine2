using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class CancelMyPredictionCommandValidator : AbstractValidator<CancelMyPredictionCommand>
    {
        public CancelMyPredictionCommandValidator()
        {
            RuleFor(x => x.PredictionId)
                .GreaterThanOrEqualTo(1).WithMessage("PredictionId must be greater than or equal to 1.");
        }
    }
}
