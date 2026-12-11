using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQuery : IRequest<OperationResult<PagedResult<TournamentListItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing nime seest
        public string Name { get; set; }

        // Fikseeritud väärtus: ainult turniirid, kus see võistkond mängib
        public int? TeamId { get; set; }

        // Erijuht: true = turniiril on vähemalt üks mäng, false = turniiril pole ühtegi mängu
        public bool? HasMatches { get; set; }

        // Vahemik: turniiri mängude arv
        public int? MatchCountFrom { get; set; }
        public int? MatchCountTo { get; set; }
    }
}
