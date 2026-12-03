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
    public class ChangeMyPredictionCommandHandler : IRequestHandler<ChangeMyPredictionCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeMyPredictionCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangeMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            // Otsime ainult sisseloginud kasutaja enda ennustuste hulgast. Teise kasutaja ennustuse puhul
            // on vastus sama mis olematu ennustuse puhul, et mitte paljastada, kas see ennustus olemas on.
            var prediction = await _dbContext.Predictions
                .Include(item => item.Match)
                .Where(item => item.Id == request.PredictionId && item.UserId == currentUserId)
                .FirstOrDefaultAsync(cancellationToken);

            if (prediction == null)
            {
                return result.AddPropertyError("PredictionId", "Cannot find your prediction with ID " + request.PredictionId);
            }

            if (prediction.Match.StartTime <= DateTime.UtcNow)
            {
                return result.AddPropertyError("PredictionId", "The prediction can be changed only until the match starts.");
            }

            prediction.HomeTeamGoals = request.HomeTeamGoals;
            prediction.AwayTeamGoals = request.AwayTeamGoals;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
