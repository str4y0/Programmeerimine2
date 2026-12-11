using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Predictions
{
    public class ListPredictionsQueryHandler : IRequestHandler<ListPredictionsQuery, OperationResult<PagedResult<PredictionListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListPredictionsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<PredictionListItemDto>>> Handle(ListPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PredictionListItemDto>>();
            result.Value = PagedResult<PredictionListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda
            if (request.UserId.HasValue && request.UserId.Value <= 0)
            {
                return result;
            }

            if (request.MatchId.HasValue && request.MatchId.Value <= 0)
            {
                return result;
            }

            if (request.TournamentId.HasValue && request.TournamentId.Value <= 0)
            {
                return result;
            }

            if (request.Stage.HasValue && !Enum.IsDefined(typeof(MatchStage), request.Stage.Value))
            {
                return result;
            }

            // Ennustusi ei saa teha tulevikus
            if (request.PredictedFrom.HasValue && request.PredictedFrom.Value > DateTime.UtcNow)
            {
                return result;
            }

            if (request.PredictedFrom.HasValue && request.PredictedTo.HasValue &&
                request.PredictedFrom.Value.Date > request.PredictedTo.Value.Date)
            {
                return result;
            }

            // Punkte on 0 kuni PredictionScoring.ExactScorePoints
            if (!PointsRangeIsPossible(request.PointsFrom, request.PointsTo))
            {
                return result;
            }

            // Punktideta ennustusel ei saa punkte olla
            if (request.IsScored == false && (request.PointsFrom.HasValue || request.PointsTo.HasValue))
            {
                return result;
            }

            var query = _dbContext.Predictions.AsNoTracking();

            if (request.UserId.HasValue)
            {
                var userId = request.UserId.Value;
                query = query.Where(prediction => prediction.UserId == userId);
            }

            if (request.MatchId.HasValue)
            {
                var matchId = request.MatchId.Value;
                query = query.Where(prediction => prediction.MatchId == matchId);
            }

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(prediction => prediction.Match.TournamentId == tournamentId);
            }

            if (request.Stage.HasValue)
            {
                var stage = request.Stage.Value;
                query = query.Where(prediction => prediction.Match.Stage == stage);
            }

            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                var userName = request.UserName.Trim();
                query = query.Where(prediction => prediction.User.Name.Contains(userName));
            }

            if (request.PredictedFrom.HasValue)
            {
                var predictedFrom = request.PredictedFrom.Value.Date;
                query = query.Where(prediction => prediction.PredictedAt >= predictedFrom);
            }

            if (request.PredictedTo.HasValue)
            {
                // PredictedTo on kaasa arvatud, seega võtame kogu selle päeva
                var predictedTo = request.PredictedTo.Value.Date.AddDays(1);
                query = query.Where(prediction => prediction.PredictedAt < predictedTo);
            }

            if (request.PointsFrom.HasValue)
            {
                var pointsFrom = request.PointsFrom.Value;
                query = query.Where(prediction => prediction.Points >= pointsFrom);
            }

            if (request.PointsTo.HasValue)
            {
                var pointsTo = request.PointsTo.Value;
                query = query.Where(prediction => prediction.Points <= pointsTo);
            }

            if (request.IsScored.HasValue)
            {
                if (request.IsScored.Value)
                {
                    query = query.Where(prediction => prediction.Points != null);
                }
                else
                {
                    query = query.Where(prediction => prediction.Points == null);
                }
            }

            result.Value = await query
                .OrderByDescending(prediction => prediction.PredictedAt)
                .ThenBy(prediction => prediction.Id)
                .Select(prediction => new PredictionListItemDto
                {
                    Id = prediction.Id,
                    UserName = prediction.User.Name,
                    TournamentName = prediction.Match.Tournament.Name,
                    Stage = prediction.Match.Stage,
                    HomeTeamName = prediction.Match.HomeTeam.Name,
                    AwayTeamName = prediction.Match.AwayTeam.Name,
                    PredictedHomeGoals = prediction.HomeTeamGoals,
                    PredictedAwayGoals = prediction.AwayTeamGoals,
                    Points = prediction.Points,
                    PredictedAt = prediction.PredictedAt
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }

        // false, kui punktide vahemikku ei jää ühtegi võimalikku väärtust (0..ExactScorePoints)
        private static bool PointsRangeIsPossible(int? from, int? to)
        {
            if (from.HasValue && from.Value > PredictionScoring.ExactScorePoints)
            {
                return false;
            }

            if (to.HasValue && to.Value < 0)
            {
                return false;
            }

            if (from.HasValue && to.HasValue && from.Value > to.Value)
            {
                return false;
            }

            return true;
        }
    }
}
