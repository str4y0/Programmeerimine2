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
    public class MatchDetailsQueryHandler : IRequestHandler<MatchDetailsQuery, OperationResult<PublicMatchDto>>
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public MatchDetailsQueryHandler(
            IMatchRepository matchRepository,
            IPredictionRepository predictionRepository,
            IUserProvider userProvider)
        {
            _matchRepository = matchRepository;
            _predictionRepository = predictionRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicMatchDto>> Handle(MatchDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicMatchDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var now = DateTime.UtcNow;

            var match = await _matchRepository.GetByIdAsync(request.Id);
            if (match == null)
            {
                return result;
            }

            var dto = match.ToPublicMatchDto(now);

            var myPredictions = await _predictionRepository.ListByUserAndMatchesAsync(userId.Value, new[] { dto.Id });
            new[] { dto }.AttachMyPredictions(myPredictions);

            result.Value = dto;

            return result;
        }
    }
}
