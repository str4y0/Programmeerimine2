using System;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja enda ennustused (ennustuste ajalugu). Filter: All, Upcoming, Past.
    // Kõik teised filtrid on valikulised ja töötavad ainult selle kasutaja ennustuste hulgas.
    public class MyPredictionsQuery : IRequest<OperationResult<PagedResult<MyPredictionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public MyPredictionsFilter Filter { get; set; }

        // Fikseeritud väärtused
        public int? TournamentId { get; set; }
        public MatchStage? Stage { get; set; }

        // Otsing kodu- või külalisvõistkonna nime seest
        public string TeamName { get; set; }

        // Vahemik: ennustuse tegemise kuupäev (PredictedTo on kaasa arvatud, st kogu see päev)
        public DateTime? PredictedFrom { get; set; }
        public DateTime? PredictedTo { get; set; }

        // Vahemik: ennustuse eest saadud punktid
        public int? PointsFrom { get; set; }
        public int? PointsTo { get; set; }

        // Erijuht: true = punktid on juba arvutatud, false = punkte pole veel
        public bool? IsScored { get; set; }
    }
}
