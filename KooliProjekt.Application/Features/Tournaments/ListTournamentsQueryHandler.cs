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

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryHandler : IRequestHandler<ListTournamentsQuery, OperationResult<PagedResult<TournamentListItemDto>>>
    {
        private readonly ITournamentRepository _tournamentRepository;

        public ListTournamentsQueryHandler(ITournamentRepository tournamentRepository)
        {
            _tournamentRepository = tournamentRepository;
        }

        public async Task<OperationResult<PagedResult<TournamentListItemDto>>> Handle(ListTournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TournamentListItemDto>>();

            var tournaments = await _tournamentRepository.ListAsync(request.Page, request.PageSize);

            result.Value = tournaments.Map(tournament => new TournamentListItemDto
            {
                Id = tournament.Id,
                Name = tournament.Name
            });

            return result;
        }
    }
}
