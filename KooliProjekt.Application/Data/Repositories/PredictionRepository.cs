using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class PredictionRepository : BaseRepository<Prediction>, IPredictionRepository
    {
        public PredictionRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Ennustus koos mängu, turniiri ja võistkondadega
        private IQueryable<Prediction> WithMatchDetails()
        {
            return DbContext.Predictions
                .Include(prediction => prediction.Match).ThenInclude(match => match.Tournament)
                .Include(prediction => prediction.Match).ThenInclude(match => match.HomeTeam)
                .Include(prediction => prediction.Match).ThenInclude(match => match.AwayTeam);
        }

        // Sama + kasutaja (admini vaates on vaja kasutaja nime)
        private IQueryable<Prediction> WithDetails()
        {
            return WithMatchDetails()
                .Include(prediction => prediction.User);
        }

        public override async Task<Prediction> GetByIdAsync(int id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(prediction => prediction.Id == id);
        }

        public override async Task<PagedResult<Prediction>> ListAsync(int pageNumber, int pageSize)
        {
            return await WithDetails()
                .AsNoTracking()
                .OrderByDescending(prediction => prediction.PredictedAt)
                .ThenBy(prediction => prediction.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<Prediction> GetByIdForUserAsync(int id, int userId)
        {
            return await WithMatchDetails()
                .FirstOrDefaultAsync(prediction => prediction.Id == id && prediction.UserId == userId);
        }

        public async Task<List<Prediction>> ListAllByUserAsync(int userId)
        {
            return await WithMatchDetails()
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId)
                .OrderByDescending(prediction => prediction.PredictedAt)
                .ToListAsync();
        }

        public async Task<PagedResult<Prediction>> ListByUserAsync(int userId, bool? upcomingMatches, DateTime now, int pageNumber, int pageSize)
        {
            var predictions = WithMatchDetails()
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId);

            if (upcomingMatches == true)
            {
                predictions = predictions.Where(prediction => prediction.Match.StartTime > now);
            }
            else if (upcomingMatches == false)
            {
                predictions = predictions.Where(prediction => prediction.Match.StartTime <= now);
            }

            return await predictions
                .OrderByDescending(prediction => prediction.Match.StartTime)
                .ThenBy(prediction => prediction.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<List<Prediction>> ListByMatchAsync(int matchId)
        {
            return await DbContext.Predictions
                .Where(prediction => prediction.MatchId == matchId)
                .ToListAsync();
        }

        public async Task<List<Prediction>> ListByUserAndMatchesAsync(int userId, IEnumerable<int> matchIds)
        {
            var ids = matchIds.ToList();

            return await DbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId && ids.Contains(prediction.MatchId))
                .ToListAsync();
        }

        public async Task<int> CountByMatchAsync(int matchId)
        {
            return await DbContext.Predictions
                .CountAsync(prediction => prediction.MatchId == matchId);
        }

        public async Task<bool> ExistsAsync(int userId, int matchId)
        {
            return await DbContext.Predictions
                .AnyAsync(prediction => prediction.UserId == userId && prediction.MatchId == matchId);
        }

        public async Task<List<int?>> ListPointsByUserAsync(int userId)
        {
            return await DbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == userId)
                .Select(prediction => prediction.Points)
                .ToListAsync();
        }

        public async Task<Dictionary<int, int>> GetTotalPointsByUserAsync(IEnumerable<int> userIds = null)
        {
            var predictions = DbContext.Predictions.AsNoTracking();

            if (userIds != null)
            {
                var ids = userIds.ToList();
                predictions = predictions.Where(prediction => ids.Contains(prediction.UserId));
            }

            var totals = await predictions
                .GroupBy(prediction => prediction.UserId)
                .Select(group => new { UserId = group.Key, Total = group.Sum(prediction => prediction.Points ?? 0) })
                .ToListAsync();

            return totals.ToDictionary(item => item.UserId, item => item.Total);
        }
    }
}
