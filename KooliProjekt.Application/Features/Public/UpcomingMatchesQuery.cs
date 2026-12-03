using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Mängud, millele saab praegu ennustust teha (võistkonnad teada ja mäng pole alanud).
    // TournamentId on valikuline filter. OnlyWithoutMyPrediction = true näitab ainult mänge,
    // millele sisseloginud kasutaja pole veel ennustust teinud.
    public class UpcomingMatchesQuery : IRequest<OperationResult<PagedResult<PublicMatchDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int? TournamentId { get; set; }
        public bool OnlyWithoutMyPrediction { get; set; }
    }
}
