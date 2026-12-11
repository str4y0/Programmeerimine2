using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPredictionsQueryValidator : AbstractValidator<MyPredictionsQuery>
    {
        public MyPredictionsQueryValidator()
        {
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be greater than or equal to 1.");

            RuleFor(x => x.PageSize)
                .GreaterThanOrEqualTo(1).WithMessage("PageSize must be greater than or equal to 1.")
                .LessThanOrEqualTo(100).WithMessage("PageSize must not exceed 100.");

            RuleFor(x => x.Filter)
                .IsInEnum().WithMessage("Filter must be one of: All, Upcoming, Past.");

            RuleFor(x => x.TeamName)
                .MaximumLength(100).WithMessage("TeamName must not exceed 100 characters.");
        }
    }
}
