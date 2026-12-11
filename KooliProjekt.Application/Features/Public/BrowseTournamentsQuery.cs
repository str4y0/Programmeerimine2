using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Turniiride sirvimine (avalik info). Kõik filtrid on valikulised.
    public class BrowseTournamentsQuery : IRequest<OperationResult<PagedResult<TournamentListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsib turniiri nimest
        public string Search { get; set; }

        // Fikseeritud väärtus: ainult turniirid, kus see võistkond mängib
        public int? TeamId { get; set; }

        // Erijuht: true = turniiril on mänge, millele saab veel ennustada; false = pole
        public bool? HasUpcomingMatches { get; set; }

        // Vahemik: turniiri mängude arv
        public int? MatchCountFrom { get; set; }
        public int? MatchCountTo { get; set; }
    }
}
