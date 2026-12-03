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
    public class CancelMyPredictionCommandHandler : IRequestHandler<CancelMyPredictionCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public CancelMyPredictionCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(CancelMyPredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            // Ainult sisseloginud kasutaja enda ennustus (vt. ChangeMyPredictionCommandHandler)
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
                return result.AddPropertyError("PredictionId", "The prediction can be cancelled only until the match starts.");
            }

            _dbContext.Predictions.Remove(prediction);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
