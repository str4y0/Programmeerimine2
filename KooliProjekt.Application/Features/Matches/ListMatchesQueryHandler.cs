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

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryHandler : IRequestHandler<ListMatchesQuery, OperationResult<PagedResult<MatchListItemDto>>>
    {
        private readonly IMatchRepository _matchRepository;

        public ListMatchesQueryHandler(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        public async Task<OperationResult<PagedResult<MatchListItemDto>>> Handle(ListMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MatchListItemDto>>();

            var matches = await _matchRepository.ListAsync(request.Page, request.PageSize);

            result.Value = matches.Map(match => new MatchListItemDto
            {
                Id = match.Id,
                TournamentName = match.Tournament.Name,
                Stage = match.Stage,
                StartTime = match.StartTime,
                HomeTeamName = match.HomeTeam?.Name,
                AwayTeamName = match.AwayTeam?.Name,
                HomeTeamGoals = match.HomeTeamGoals,
                AwayTeamGoals = match.AwayTeamGoals
            });

            return result;
        }
    }
}
