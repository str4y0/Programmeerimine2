using System;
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
    public class MyPredictionQueryHandler : IRequestHandler<MyPredictionQuery, OperationResult<MyPredictionDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyPredictionQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<MyPredictionDto>> Handle(MyPredictionQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MyPredictionDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            // Ennustus peab kuuluma sisseloginud kasutajale, muidu jääb Value tühjaks ja vastus on 404
            result.Value = await _dbContext.Predictions
                .AsNoTracking()
                .Where(prediction => prediction.Id == request.Id && prediction.UserId == currentUserId)
                .ToMyPredictionDto(DateTime.UtcNow)
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
