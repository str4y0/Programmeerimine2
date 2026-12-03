using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    // Üks rida edetabelis
    internal class Standing
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public int TotalPoints { get; set; }
        public int Rank { get; set; }
    }

    // Edetabeli arvutus, mida kasutavad nii edetabel (LeaderboardQuery) kui ka minu koht (MyStatisticsQuery)
    internal static class StandingsLoader
    {
        public static async Task<List<Standing>> LoadAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken)
        {
            // Punktid arvutatakse samal viisil nagu ListUsersQueryHandler'is
            var standings = await dbContext.Users
                .AsNoTracking()
                .Select(user => new Standing
                {
                    UserId = user.Id,
                    Name = user.Name,
                    TotalPoints = dbContext.Predictions
                        .Where(prediction => prediction.UserId == user.Id)
                        .Sum(prediction => prediction.Points ?? 0)
                })
                .ToListAsync(cancellationToken);

            standings = standings
                .OrderByDescending(standing => standing.TotalPoints)
                .ThenBy(standing => standing.Name)
                .ThenBy(standing => standing.UserId)
                .ToList();

            // Võrdsete punktidega kasutajatel on sama koht (1, 2, 2, 4, ...)
            for (var i = 0; i < standings.Count; i++)
            {
                if (i > 0 && standings[i].TotalPoints == standings[i - 1].TotalPoints)
                {
                    standings[i].Rank = standings[i - 1].Rank;
                }
                else
                {
                    standings[i].Rank = i + 1;
                }
            }

            return standings;
        }
    }
}
