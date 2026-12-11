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

namespace KooliProjekt.Application.Features.Matches
{
    public class ListMatchesQueryHandler : IRequestHandler<ListMatchesQuery, OperationResult<PagedResult<MatchListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListMatchesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<MatchListItemDto>>> Handle(ListMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MatchListItemDto>>();
            result.Value = PagedResult<MatchListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda
            if (request.TournamentId.HasValue && request.TournamentId.Value <= 0)
            {
                return result;
            }

            if (request.Stage.HasValue && !Enum.IsDefined(typeof(MatchStage), request.Stage.Value))
            {
                return result;
            }

            if (request.StartFrom.HasValue && request.StartTo.HasValue &&
                request.StartFrom.Value.Date > request.StartTo.Value.Date)
            {
                return result;
            }

            // Kui tulemus on sisestatud, peavad mõlemad võistkonnad olema teada (vt. SaveMatchCommandValidator)
            if (request.HasResult == true && request.TeamsKnown == false)
            {
                return result;
            }

            // Mängule, kus võistkonnad on teadmata, ei saa ennustusi teha (vt. MakePredictionCommandHandler)
            if (request.HasPredictions == true && request.TeamsKnown == false)
            {
                return result;
            }

            var query = _dbContext.Matches.AsNoTracking();

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(match => match.TournamentId == tournamentId);
            }

            if (request.Stage.HasValue)
            {
                var stage = request.Stage.Value;
                query = query.Where(match => match.Stage == stage);
            }

            if (!string.IsNullOrWhiteSpace(request.TeamName))
            {
                var teamName = request.TeamName.Trim();
                query = query.Where(match => match.HomeTeam.Name.Contains(teamName) || match.AwayTeam.Name.Contains(teamName));
            }

            if (request.StartFrom.HasValue)
            {
                var startFrom = request.StartFrom.Value.Date;
                query = query.Where(match => match.StartTime >= startFrom);
            }

            if (request.StartTo.HasValue)
            {
                // StartTo on kaasa arvatud, seega võtame kogu selle päeva
                var startTo = request.StartTo.Value.Date.AddDays(1);
                query = query.Where(match => match.StartTime < startTo);
            }

            if (request.HasResult.HasValue)
            {
                if (request.HasResult.Value)
                {
                    query = query.Where(match => match.HomeTeamGoals != null && match.AwayTeamGoals != null);
                }
                else
                {
                    query = query.Where(match => match.HomeTeamGoals == null || match.AwayTeamGoals == null);
                }
            }

            if (request.TeamsKnown.HasValue)
            {
                if (request.TeamsKnown.Value)
                {
                    query = query.Where(match => match.HomeTeamId != null && match.AwayTeamId != null);
                }
                else
                {
                    query = query.Where(match => match.HomeTeamId == null || match.AwayTeamId == null);
                }
            }

            if (request.HasPredictions.HasValue)
            {
                if (request.HasPredictions.Value)
                {
                    query = query.Where(match => _dbContext.Predictions.Any(prediction => prediction.MatchId == match.Id));
                }
                else
                {
                    query = query.Where(match => !_dbContext.Predictions.Any(prediction => prediction.MatchId == match.Id));
                }
            }

            result.Value = await query
                .OrderByDescending(match => match.StartTime)
                .ThenBy(match => match.Id)
                .Select(match => new MatchListItemDto
                {
                    Id = match.Id,
                    TournamentName = match.Tournament.Name,
                    Stage = match.Stage,
                    StartTime = match.StartTime,
                    HomeTeamName = match.HomeTeam.Name,
                    AwayTeamName = match.AwayTeam.Name,
                    HomeTeamGoals = match.HomeTeamGoals,
                    AwayTeamGoals = match.AwayTeamGoals
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
