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

            // Sama tingimus, mida kontrollitakse ennustuse tegemisel (MakePredictionCommandHandler)
            var matches = _dbContext.Matches
                .AsNoTracking()
                .Where(match => match.HomeTeamId != null && match.AwayTeamId != null && match.StartTime > now);

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                matches = matches.Where(match => match.TournamentId == tournamentId);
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
