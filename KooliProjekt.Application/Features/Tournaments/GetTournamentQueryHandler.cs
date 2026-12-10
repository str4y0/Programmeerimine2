using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class GetTournamentQueryHandler : IRequestHandler<GetTournamentQuery, OperationResult<TournamentDto>>
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IMatchRepository _matchRepository;

        public GetTournamentQueryHandler(ITournamentRepository tournamentRepository, IMatchRepository matchRepository)
        {
            _tournamentRepository = tournamentRepository;
            _matchRepository = matchRepository;
        }

        public async Task<OperationResult<TournamentDto>> Handle(GetTournamentQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<TournamentDto>();

            var tournament = await _tournamentRepository.GetByIdAsync(request.Id);
            if (tournament == null)
            {
                return result;
            }

            // Turniiri mängud eraldi päringuga (Tournament klassis puudub Matches navigatsiooniomadus)
            var matches = await _matchRepository.ListByTournamentAsync(request.Id);

            result.Value = new TournamentDto
            {
                Id = tournament.Id,
                Name = tournament.Name,
                Matches = matches.Select(match => new TournamentMatchDto
                {
                    Id = match.Id,
                    Stage = match.Stage,
                    StartTime = match.StartTime,
                    HomeTeamName = match.HomeTeam?.Name,
                    AwayTeamName = match.AwayTeam?.Name,
                    HomeTeamGoals = match.HomeTeamGoals,
                    AwayTeamGoals = match.AwayTeamGoals
                }).ToList()
            };

            return result;
        }
    }
}
