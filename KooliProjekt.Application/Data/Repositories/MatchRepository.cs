using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class MatchRepository : BaseRepository<Match>, IMatchRepository
    {
        public MatchRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Mängu päringud vajavad peaaegu alati ka turniiri ja võistkondade nimesid
        private IQueryable<Match> WithDetails()
        {
            return DbContext.Matches
                .Include(match => match.Tournament)
                .Include(match => match.HomeTeam)
                .Include(match => match.AwayTeam);
        }

        public override async Task<Match> GetByIdAsync(int id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(match => match.Id == id);
        }

        public override async Task<PagedResult<Match>> ListAsync(int pageNumber, int pageSize)
        {
            return await WithDetails()
                .AsNoTracking()
                .OrderByDescending(match => match.StartTime)
                .ThenBy(match => match.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<List<Match>> ListByTournamentAsync(int tournamentId)
        {
            return await WithDetails()
                .AsNoTracking()
                .Where(match => match.TournamentId == tournamentId)
                .OrderBy(match => match.StartTime)
                .ThenBy(match => match.Id)
                .ToListAsync();
        }

        public async Task<PagedResult<Match>> ListUpcomingAsync(
            int? tournamentId,
            int? withoutPredictionOfUserId,
            DateTime now,
            int pageNumber,
            int pageSize)
        {
            var matches = WithDetails()
                .AsNoTracking()
                .Where(match => match.HomeTeamId != null && match.AwayTeamId != null && match.StartTime > now);

            if (tournamentId.HasValue)
            {
                var id = tournamentId.Value;
                matches = matches.Where(match => match.TournamentId == id);
            }

            if (withoutPredictionOfUserId.HasValue)
            {
                var userId = withoutPredictionOfUserId.Value;
                matches = matches.Where(match => !DbContext.Predictions
                    .Any(prediction => prediction.MatchId == match.Id && prediction.UserId == userId));
            }

            return await matches
                .OrderBy(match => match.StartTime)
                .ThenBy(match => match.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<bool> IsTeamUsedAsync(int teamId)
        {
            return await DbContext.Matches
                .AnyAsync(match => match.HomeTeamId == teamId || match.AwayTeamId == teamId);
        }
    }
}
