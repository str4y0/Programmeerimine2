using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CancelMyPredictionCommandHandler : IRequestHandler<CancelMyPredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public CancelMyPredictionCommandHandler(IPredictionRepository predictionRepository, IUserProvider userProvider)
        {
            _predictionRepository = predictionRepository;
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
            var prediction = await _predictionRepository.GetByIdForUserAsync(request.PredictionId, currentUserId);

            if (prediction == null)
            {
                return result.AddPropertyError("PredictionId", "Cannot find your prediction with ID " + request.PredictionId);
            }

            if (prediction.Match.StartTime <= DateTime.UtcNow)
            {
                return result.AddPropertyError("PredictionId", "The prediction can be cancelled only until the match starts.");
            }

            await _predictionRepository.DeleteAsync(prediction.Id);

            return result;
        }
    }
}
