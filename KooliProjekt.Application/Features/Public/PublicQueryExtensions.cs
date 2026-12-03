using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    // Public feature'i päringute ühised abimeetodid
    internal static class PublicQueryExtensions
    {
        // Teisendab mängud lõppkasutaja kujule. Kasutaja enda ennustus lisatakse eraldi (AttachMyPredictionsAsync).
        public static IQueryable<PublicMatchDto> ToPublicMatchDto(this IQueryable<Match> matches, DateTime now)
        {
            return matches.Select(match => new PublicMatchDto
            {
                Id = match.Id,
                TournamentId = match.TournamentId,
                TournamentName = match.Tournament.Name,
                Stage = match.Stage,
                StartTime = match.StartTime,
                HomeTeamId = match.HomeTeamId,
                HomeTeamName = match.HomeTeam.Name,
                AwayTeamId = match.AwayTeamId,
                AwayTeamName = match.AwayTeam.Name,
                HomeTeamGoals = match.HomeTeamGoals,
                AwayTeamGoals = match.AwayTeamGoals,
                CanPredict = match.HomeTeamId != null && match.AwayTeamId != null && match.StartTime > now
            });
        }

        // Lisab mängudele sisseloginud kasutaja enda ennustused. Teiste kasutajate ennustusi ei loeta üldse.
        public static async Task AttachMyPredictionsAsync(
            this ApplicationDbContext dbContext,
            IEnumerable<PublicMatchDto> matches,
            int userId,
            CancellationToken cancellationToken)
        {
            var matchList = matches.ToList();
            if (matchList.Count == 0)
            {
                return;
            }

            var matchIds = matchList.Select(match => match.Id).ToList();

            var myPredictions = await dbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId && matchIds.Contains(prediction.MatchId))
                .Select(prediction => new
                {
                    prediction.Id,
                    prediction.MatchId,
                    prediction.HomeTeamGoals,
                    prediction.AwayTeamGoals,
                    prediction.PredictedAt,
                    prediction.Points
                })
                .ToListAsync(cancellationToken);

            // Kasutaja + mäng on unikaalne, seega ühel mängul on kasutajal maksimaalselt üks ennustus
            var byMatchId = myPredictions.ToDictionary(item => item.MatchId);

            foreach (var match in matchList)
            {
                if (byMatchId.TryGetValue(match.Id, out var mine))
                {
                    match.MyPrediction = new MyPredictionSummaryDto
                    {
                        Id = mine.Id,
                        HomeTeamGoals = mine.HomeTeamGoals,
                        AwayTeamGoals = mine.AwayTeamGoals,
                        PredictedAt = mine.PredictedAt,
                        Points = mine.Points
                    };
                }
            }
        }

        // Teisendab ennustused ennustuste ajaloo kujule. Filtreerimine (kasutaja järgi) tehakse enne seda.
        public static IQueryable<MyPredictionDto> ToMyPredictionDto(this IQueryable<Prediction> predictions, DateTime now)
        {
            return predictions.Select(prediction => new MyPredictionDto
            {
                Id = prediction.Id,
                MatchId = prediction.MatchId,
                TournamentName = prediction.Match.Tournament.Name,
                Stage = prediction.Match.Stage,
                MatchStartTime = prediction.Match.StartTime,
                HomeTeamId = prediction.Match.HomeTeamId,
                HomeTeamName = prediction.Match.HomeTeam.Name,
                AwayTeamId = prediction.Match.AwayTeamId,
                AwayTeamName = prediction.Match.AwayTeam.Name,
                PredictedHomeGoals = prediction.HomeTeamGoals,
                PredictedAwayGoals = prediction.AwayTeamGoals,
                PredictedAt = prediction.PredictedAt,
                ActualHomeGoals = prediction.Match.HomeTeamGoals,
                ActualAwayGoals = prediction.Match.AwayTeamGoals,
                Points = prediction.Points,
                CanChange = prediction.Match.StartTime > now
            });
        }
    }
}
