using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;

namespace KooliProjekt.Application.Features.Public
{
    // Public feature'i ühised entity => DTO teisendused
    internal static class PublicQueryExtensions
    {
        // Teisendab mängu lõppkasutaja kujule. Kasutaja enda ennustus lisatakse eraldi (AttachMyPredictions).
        // Mängul peavad olema laetud Tournament, HomeTeam ja AwayTeam.
        public static PublicMatchDto ToPublicMatchDto(this Match match, DateTime now)
        {
            return new PublicMatchDto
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
                CanPredict = match.HomeTeamId != null && match.AwayTeamId != null && match.StartTime > now
            };
        }

        // Lisab mängudele sisseloginud kasutaja enda ennustused. Teiste kasutajate ennustusi ei loeta üldse
        // (repository'st küsitakse ainult selle kasutaja ennustusi).
        public static void AttachMyPredictions(this IEnumerable<PublicMatchDto> matches, IEnumerable<Prediction> myPredictions)
        {
            // Kasutaja + mäng on unikaalne, seega ühel mängul on kasutajal maksimaalselt üks ennustus
            var byMatchId = myPredictions.ToDictionary(prediction => prediction.MatchId);

            foreach (var match in matches)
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

        // Teisendab ennustuse ennustuste ajaloo kujule. Ennustusel peavad olema laetud Match, Match.Tournament,
        // Match.HomeTeam ja Match.AwayTeam.
        public static MyPredictionDto ToMyPredictionDto(this Prediction prediction, DateTime now)
        {
            return new MyPredictionDto
            {
                Id = prediction.Id,
                MatchId = prediction.MatchId,
                TournamentName = prediction.Match.Tournament.Name,
                Stage = prediction.Match.Stage,
                MatchStartTime = prediction.Match.StartTime,
                HomeTeamId = prediction.Match.HomeTeamId,
                HomeTeamName = prediction.Match.HomeTeam?.Name,
                AwayTeamId = prediction.Match.AwayTeamId,
                AwayTeamName = prediction.Match.AwayTeam?.Name,
                PredictedHomeGoals = prediction.HomeTeamGoals,
                PredictedAwayGoals = prediction.AwayTeamGoals,
                PredictedAt = prediction.PredictedAt,
                ActualHomeGoals = prediction.Match.HomeTeamGoals,
                ActualAwayGoals = prediction.Match.AwayTeamGoals,
                Points = prediction.Points,
                CanChange = prediction.Match.StartTime > now
            };
        }
    }
}
