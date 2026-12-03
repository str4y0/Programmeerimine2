using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Turniiride sirvimine (avalik info). Search on valikuline: otsib turniiri nimest.
    public class BrowseTournamentsQuery : IRequest<OperationResult<PagedResult<TournamentListItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public string Search { get; set; }
    }
}
