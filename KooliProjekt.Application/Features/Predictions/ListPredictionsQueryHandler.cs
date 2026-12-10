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

namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQueryHandler : IRequestHandler<ListPredictionsQuery, OperationResult<PagedResult<PredictionListItemDto>>>
    {
        private readonly IPredictionRepository _predictionRepository;

        public ListPredictionsQueryHandler(IPredictionRepository predictionRepository)
        {
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult<PagedResult<PredictionListItemDto>>> Handle(ListPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PredictionListItemDto>>();

            var predictions = await _predictionRepository.ListAsync(request.Page, request.PageSize);

            result.Value = predictions.Map(prediction => new PredictionListItemDto
            {
                Id = prediction.Id,
                UserName = prediction.User.Name,
                TournamentName = prediction.Match.Tournament.Name,
                Stage = prediction.Match.Stage,
                HomeTeamName = prediction.Match.HomeTeam?.Name,
                AwayTeamName = prediction.Match.AwayTeam?.Name,
                PredictedHomeGoals = prediction.HomeTeamGoals,
                PredictedAwayGoals = prediction.AwayTeamGoals,
                Points = prediction.Points,
                PredictedAt = prediction.PredictedAt
            });

            return result;
        }
    }
}
