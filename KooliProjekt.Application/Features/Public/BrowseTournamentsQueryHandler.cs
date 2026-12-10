using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class BrowseTournamentsQueryHandler : IRequestHandler<BrowseTournamentsQuery, OperationResult<PagedResult<TournamentListItemDto>>>
    {
        private readonly ITournamentRepository _tournamentRepository;

        public BrowseTournamentsQueryHandler(ITournamentRepository tournamentRepository)
        {
            _tournamentRepository = tournamentRepository;
        }

        public async Task<OperationResult<PagedResult<TournamentListItemDto>>> Handle(BrowseTournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TournamentListItemDto>>();

            var tournaments = await _tournamentRepository.SearchAsync(request.Search, request.Page, request.PageSize);

            result.Value = tournaments.Map(tournament => new TournamentListItemDto
            {
                Id = tournament.Id,
                Name = tournament.Name
            });

            return result;
        }
    }
}
