using System;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQuery : IRequest<OperationResult<PagedResult<MatchListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtused
        public int? TournamentId { get; set; }
        public MatchStage? Stage { get; set; }

        // Otsing kodu- või külalisvõistkonna nime seest
        public string TeamName { get; set; }

        // Vahemik: mängu alguse kuupäev (StartTo on kaasa arvatud, st kogu see päev)
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }

        // Erijuhud
        // true = tulemus on sisestatud, false = tulemus puudub
        public bool? HasResult { get; set; }
        // true = mõlemad võistkonnad on teada, false = vähemalt üks võistkond on veel teadmata
        public bool? TeamsKnown { get; set; }
        // true = mängule on ennustusi tehtud, false = ennustusi pole (mängu saab kustutada)
        public bool? HasPredictions { get; set; }
    }
}
