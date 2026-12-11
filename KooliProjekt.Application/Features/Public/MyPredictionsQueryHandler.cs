using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPredictionsQueryHandler : IRequestHandler<MyPredictionsQuery, OperationResult<PagedResult<MyPredictionDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyPredictionsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<MyPredictionDto>>> Handle(MyPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MyPredictionDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;
            var now = DateTime.UtcNow;

            result.Value = PagedResult<MyPredictionDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda
            if (request.TournamentId.HasValue && request.TournamentId.Value <= 0)
            {
                return result;
            }

            if (request.Stage.HasValue && !Enum.IsDefined(typeof(MatchStage), request.Stage.Value))
            {
                return result;
            }

            // Ennustusi ei saa teha tulevikus
            if (request.PredictedFrom.HasValue && request.PredictedFrom.Value > now)
            {
                return result;
            }

            if (request.PredictedFrom.HasValue && request.PredictedTo.HasValue &&
                request.PredictedFrom.Value.Date > request.PredictedTo.Value.Date)
            {
                return result;
            }

            // Punkte on 0 kuni PredictionScoring.ExactScorePoints
            if (request.PointsFrom.HasValue && request.PointsFrom.Value > PredictionScoring.ExactScorePoints)
            {
                return result;
            }

            if (request.PointsTo.HasValue && request.PointsTo.Value < 0)
            {
                return result;
            }

            if (request.PointsFrom.HasValue && request.PointsTo.HasValue &&
                request.PointsFrom.Value > request.PointsTo.Value)
            {
                return result;
            }

            // Punktideta ennustusel ei saa punkte olla
            if (request.IsScored == false && (request.PointsFrom.HasValue || request.PointsTo.HasValue))
            {
                return result;
            }

            // Alati ainult sisseloginud kasutaja enda ennustused
            var predictions = _dbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == currentUserId);

            if (request.Filter == MyPredictionsFilter.Upcoming)
            {
                predictions = predictions.Where(prediction => prediction.Match.StartTime > now);
            }
            else if (request.Filter == MyPredictionsFilter.Past)
            {
                predictions = predictions.Where(prediction => prediction.Match.StartTime <= now);
            }

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                predictions = predictions.Where(prediction => prediction.Match.TournamentId == tournamentId);
            }

            if (request.Stage.HasValue)
            {
                var stage = request.Stage.Value;
                predictions = predictions.Where(prediction => prediction.Match.Stage == stage);
            }

            if (!string.IsNullOrWhiteSpace(request.TeamName))
            {
                var teamName = request.TeamName.Trim();
                predictions = predictions.Where(prediction =>
                    prediction.Match.HomeTeam.Name.Contains(teamName) ||
                    prediction.Match.AwayTeam.Name.Contains(teamName));
            }

            if (request.PredictedFrom.HasValue)
            {
                var predictedFrom = request.PredictedFrom.Value.Date;
                predictions = predictions.Where(prediction => prediction.PredictedAt >= predictedFrom);
            }

            if (request.PredictedTo.HasValue)
            {
                // PredictedTo on kaasa arvatud, seega võtame kogu selle päeva
                var predictedTo = request.PredictedTo.Value.Date.AddDays(1);
                predictions = predictions.Where(prediction => prediction.PredictedAt < predictedTo);
            }

            if (request.PointsFrom.HasValue)
            {
                var pointsFrom = request.PointsFrom.Value;
                predictions = predictions.Where(prediction => prediction.Points >= pointsFrom);
            }

            if (request.PointsTo.HasValue)
            {
                var pointsTo = request.PointsTo.Value;
                predictions = predictions.Where(prediction => prediction.Points <= pointsTo);
            }

            if (request.IsScored.HasValue)
            {
                if (request.IsScored.Value)
                {
                    predictions = predictions.Where(prediction => prediction.Points != null);
                }
                else
                {
                    predictions = predictions.Where(prediction => prediction.Points == null);
                }
            }

            result.Value = await predictions
                .OrderByDescending(prediction => prediction.Match.StartTime)
                .ThenBy(prediction => prediction.Id)
                .ToMyPredictionDto(now)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
