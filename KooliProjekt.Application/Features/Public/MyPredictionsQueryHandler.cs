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
    public class MyPredictionsQueryHandler : IRequestHandler<MyPredictionsQuery, OperationResult<PagedResult<MyPredictionDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyPredictionsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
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

            // Alati ainult sisseloginud kasutaja enda ennustused
            var predictions = _dbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.UserId == currentUserId);

            if (request.Filter == MyPredictionsFilter.Upcoming)
            {
                predictions = predictions.Where(prediction => prediction.Match.StartTime > now);
            }
            else if (request.Filter == MyPredictionsFilter.Past)
            {
                predictions = predictions.Where(prediction => prediction.Match.StartTime <= now);
            }

            result.Value = await predictions
                .OrderByDescending(prediction => prediction.Match.StartTime)
                .ThenBy(prediction => prediction.Id)
                .ToMyPredictionDto(now)
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
