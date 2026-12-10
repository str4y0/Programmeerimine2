using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class GetMatchQueryHandler : IRequestHandler<GetMatchQuery, OperationResult<MatchDto>>
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IPredictionRepository _predictionRepository;

        public GetMatchQueryHandler(IMatchRepository matchRepository, IPredictionRepository predictionRepository)
        {
            _matchRepository = matchRepository;
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult<MatchDto>> Handle(GetMatchQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MatchDto>();

            var match = await _matchRepository.GetByIdAsync(request.Id);
            if (match == null)
            {
                return result;
            }

            result.Value = new MatchDto
            {
                Id = match.Id,
                TournamentId = match.TournamentId,
                TournamentName = match.Tournament.Name,
                Stage = match.Stage,
                StartTime = match.StartTime,
                HomeTeamId = match.HomeTeamId,
                HomeTeamName = match.HomeTeam?.Name,
                AwayTeamId = match.AwayTeamId,
                AwayTeamName = match.AwayTeam?.Name,
                HomeTeamGoals = match.HomeTeamGoals,
                AwayTeamGoals = match.AwayTeamGoals,
                PredictionCount = await _predictionRepository.CountByMatchAsync(match.Id)
            };

            return result;
        }
    }
}
