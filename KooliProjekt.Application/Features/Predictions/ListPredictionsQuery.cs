using System;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQuery : IRequest<OperationResult<PagedResult<PredictionListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Fikseeritud väärtused
        public int? UserId { get; set; }
        public int? MatchId { get; set; }
        public int? TournamentId { get; set; }
        public MatchStage? Stage { get; set; }

        // Otsing kasutaja nime seest
        public string UserName { get; set; }

        // Vahemik: ennustuse tegemise kuupäev (PredictedTo on kaasa arvatud, st kogu see päev)
        public DateTime? PredictedFrom { get; set; }
        public DateTime? PredictedTo { get; set; }

        // Vahemik: ennustuse eest saadud punktid
        public int? PointsFrom { get; set; }
        public int? PointsTo { get; set; }

        // Erijuht: true = punktid on juba arvutatud (mäng on lõppenud), false = punkte pole veel
        public bool? IsScored { get; set; }
    }
}
