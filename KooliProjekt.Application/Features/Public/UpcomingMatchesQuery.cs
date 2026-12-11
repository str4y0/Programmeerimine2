using System;
using KooliProjekt.Application.Data;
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
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtused
        public int? TournamentId { get; set; }
        public MatchStage? Stage { get; set; }

        // Erijuht
        public bool OnlyWithoutMyPrediction { get; set; }

        // Otsing kodu- või külalisvõistkonna nime seest
        public string TeamName { get; set; }

        // Vahemik: mängu alguse kuupäev (StartTo on kaasa arvatud, st kogu see päev)
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }
    }
}
