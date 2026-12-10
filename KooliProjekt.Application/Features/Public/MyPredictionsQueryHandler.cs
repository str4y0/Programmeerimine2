using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPredictionsQueryHandler : IRequestHandler<MyPredictionsQuery, OperationResult<PagedResult<MyPredictionDto>>>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public MyPredictionsQueryHandler(IPredictionRepository predictionRepository, IUserProvider userProvider)
        {
            _predictionRepository = predictionRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<MyPredictionDto>>> Handle(MyPredictionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MyPredictionDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;
            var now = DateTime.UtcNow;

            // null = kõik, true = mängud, mis pole veel alanud, false = alanud või lõppenud mängud
            bool? upcomingMatches = null;
            if (request.Filter == MyPredictionsFilter.Upcoming)
            {
                upcomingMatches = true;
            }
            else if (request.Filter == MyPredictionsFilter.Past)
            {
                upcomingMatches = false;
            }

            // Alati ainult sisseloginud kasutaja enda ennustused
            var predictions = await _predictionRepository.ListByUserAsync(
                currentUserId, upcomingMatches, now, request.Page, request.PageSize);

            result.Value = predictions.Map(prediction => prediction.ToMyPredictionDto(now));

            return result;
        }
    }
}
