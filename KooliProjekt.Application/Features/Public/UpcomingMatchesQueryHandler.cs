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
    public class UpcomingMatchesQueryHandler : IRequestHandler<UpcomingMatchesQuery, OperationResult<PagedResult<PublicMatchDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpcomingMatchesQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicMatchDto>>> Handle(UpcomingMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicMatchDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;
            var now = DateTime.UtcNow;

            result.Value = PagedResult<PublicMatchDto>.Empty(request.PageSize);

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

            // Tulevased mängud algavad pärast praegust hetke: kui vahemik lõppeb enne seda, ei saa mänge olla
            if (request.StartTo.HasValue && request.StartTo.Value.Date.AddDays(1) <= now)
            {
                return result;
            }

            // Sama tingimus, mida kontrollitakse ennustuse tegemisel (MakePredictionCommandHandler)
            var matches = _dbContext.Matches
                .AsNoTracking()
                .Where(match => match.HomeTeamId != null && match.AwayTeamId != null && match.StartTime > now);

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                matches = matches.Where(match => match.TournamentId == tournamentId);
            }

            if (request.Stage.HasValue)
            {
                var stage = request.Stage.Value;
                matches = matches.Where(match => match.Stage == stage);
            }

            if (!string.IsNullOrWhiteSpace(request.TeamName))
            {
                var teamName = request.TeamName.Trim();
                matches = matches.Where(match => match.HomeTeam.Name.Contains(teamName) || match.AwayTeam.Name.Contains(teamName));
            }

            if (request.StartFrom.HasValue)
            {
                var startFrom = request.StartFrom.Value.Date;
                matches = matches.Where(match => match.StartTime >= startFrom);
            }

            if (request.StartTo.HasValue)
            {
                // StartTo on kaasa arvatud, seega võtame kogu selle päeva
                var startTo = request.StartTo.Value.Date.AddDays(1);
                matches = matches.Where(match => match.StartTime < startTo);
            }

            if (request.OnlyWithoutMyPrediction)
            {
                matches = matches.Where(match => !_dbContext.Predictions
                    .Any(prediction => prediction.MatchId == match.Id && prediction.UserId == currentUserId));
            }

            var page = await matches
                .OrderBy(match => match.StartTime)
                .ThenBy(match => match.Id)
                .ToPublicMatchDto(now)
                .GetPagedAsync(request.Page, request.PageSize);

            await _dbContext.AttachMyPredictionsAsync(page.Results, currentUserId, cancellationToken);

            result.Value = page;

            return result;
        }
    }
}
