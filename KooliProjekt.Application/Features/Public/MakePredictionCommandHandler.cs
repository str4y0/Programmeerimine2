using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MakePredictionCommandHandler : IRequestHandler<MakePredictionCommand, OperationResult<int?>>
    {
        private const string AlreadyPredictedError =
            "You have already predicted this match. Change your existing prediction instead.";

        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MakePredictionCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(MakePredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;
            var now = DateTime.UtcNow;

            var userExists = await _dbContext.Users
                .AnyAsync(user => user.Id == currentUserId, cancellationToken);
            if (!userExists)
            {
                return result.AddError(PublicMessages.UserNotFound);
            }

            var match = await _dbContext.Matches
                .AsNoTracking()
                .Where(item => item.Id == request.MatchId)
                .Select(item => new { item.HomeTeamId, item.AwayTeamId, item.StartTime })
                .FirstOrDefaultAsync(cancellationToken);

            if (match == null)
            {
                return result.AddPropertyError("MatchId", "Cannot find match with ID " + request.MatchId);
            }

            // Ennustust saab teha ainult mängule, milles mõlemad võistkonnad on teada ...
            if (match.HomeTeamId == null || match.AwayTeamId == null)
            {
                return result.AddPropertyError("MatchId", "Predictions can be made only for matches where both teams are known.");
            }

            // ... ja ainult kuni mängu alguseni
            if (match.StartTime <= now)
            {
                return result.AddPropertyError("MatchId", "Predictions can be made only until the match starts.");
            }

            // Ühele mängule saab teha ainult ühe ennustuse
            var alreadyPredicted = await _dbContext.Predictions
                .AnyAsync(prediction => prediction.UserId == currentUserId && prediction.MatchId == request.MatchId, cancellationToken);
            if (alreadyPredicted)
            {
                return result.AddPropertyError("MatchId", AlreadyPredictedError);
            }

            var newPrediction = new Prediction
            {
                UserId = currentUserId,
                MatchId = request.MatchId,
                HomeTeamGoals = request.HomeTeamGoals,
                AwayTeamGoals = request.AwayTeamGoals,
                PredictedAt = now
            };

            _dbContext.Predictions.Add(newPrediction);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                // Kaks samaaegset päringut sama mängu kohta: unikaalne indeks (UserId, MatchId) ei lase teist salvestada
                return result.AddPropertyError("MatchId", AlreadyPredictedError);
            }

            result.Value = newPrediction.Id;

            return result;
        }
    }
}
