using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPredictionQueryHandler : IRequestHandler<MyPredictionQuery, OperationResult<MyPredictionDto>>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public MyPredictionQueryHandler(IPredictionRepository predictionRepository, IUserProvider userProvider)
        {
            _predictionRepository = predictionRepository;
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
            var prediction = await _predictionRepository.GetByIdForUserAsync(request.Id, currentUserId);
            if (prediction == null)
            {
                return result;
            }

            result.Value = prediction.ToMyPredictionDto(DateTime.UtcNow);

            return result;
        }
    }
}
