using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class GetPredictionQueryHandler : IRequestHandler<GetPredictionQuery, OperationResult<PredictionDto>>
    {
        private readonly IPredictionRepository _predictionRepository;

        public GetPredictionQueryHandler(IPredictionRepository predictionRepository)
        {
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult<PredictionDto>> Handle(GetPredictionQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PredictionDto>();

            var prediction = await _predictionRepository.GetByIdAsync(request.Id);
            if (prediction == null)
            {
                return result;
            }

            result.Value = new PredictionDto
            {
                Id = prediction.Id,
                UserId = prediction.UserId,
                UserName = prediction.User.Name,
                MatchId = prediction.MatchId,
                TournamentName = prediction.Match.Tournament.Name,
                Stage = prediction.Match.Stage,
                MatchStartTime = prediction.Match.StartTime,
                HomeTeamName = prediction.Match.HomeTeam?.Name,
                AwayTeamName = prediction.Match.AwayTeam?.Name,
                PredictedHomeGoals = prediction.HomeTeamGoals,
                PredictedAwayGoals = prediction.AwayTeamGoals,
                PredictedAt = prediction.PredictedAt,
                ActualHomeGoals = prediction.Match.HomeTeamGoals,
                ActualAwayGoals = prediction.Match.AwayTeamGoals,
                Points = prediction.Points
            };

            return result;
        }
    }
}
