using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQuery : IRequest<OperationResult<PagedResult<TeamDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing nime seest
        public string Name { get; set; }

        // Fikseeritud väärtus: ainult need võistkonnad, kes mängivad selle turniiri mängudes
        public int? TournamentId { get; set; }

        // Erijuht: true = võistkond on vähemalt ühes mängus, false = võistkond pole ühestki mängust osa võtnud
        public bool? HasMatches { get; set; }

        // Vahemik: mängude arv, milles võistkond osaleb (kodu- või külalisvõistkonnana)
        public int? MatchCountFrom { get; set; }
        public int? MatchCountTo { get; set; }
    }
}
