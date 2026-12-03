using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyStatisticsQueryHandler : IRequestHandler<MyStatisticsQuery, OperationResult<MyStatisticsDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyStatisticsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<MyStatisticsDto>> Handle(MyStatisticsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MyStatisticsDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            // Ainult sisseloginud kasutaja enda ennustuste punktid (null = mäng pole veel punkte andnud)
            var points = await _dbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == currentUserId)
                .Select(prediction => prediction.Points)
                .ToListAsync(cancellationToken);

            var standings = await StandingsLoader.LoadAsync(_dbContext, cancellationToken);
            var myStanding = standings.FirstOrDefault(standing => standing.UserId == currentUserId);

            result.Value = new MyStatisticsDto
            {
                TotalPoints = points.Sum(item => item ?? 0),
                PredictionsMade = points.Count,
                PredictionsScored = points.Count(item => item.HasValue),
                ExactScores = points.Count(item => item == PredictionScoring.ExactScorePoints),
                CorrectOutcomes = points.Count(item => item == PredictionScoring.CorrectOutcomePoints),
                Rank = myStanding?.Rank,
                ParticipantCount = standings.Count
            };

            return result;
        }
    }
}
