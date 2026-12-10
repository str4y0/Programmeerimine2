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
    public class UpcomingMatchesQueryHandler : IRequestHandler<UpcomingMatchesQuery, OperationResult<PagedResult<PublicMatchDto>>>
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public UpcomingMatchesQueryHandler(
            IMatchRepository matchRepository,
            IPredictionRepository predictionRepository,
            IUserProvider userProvider)
        {
            _matchRepository = matchRepository;
            _predictionRepository = predictionRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<PublicMatchDto>>> Handle(UpcomingMatchesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PublicMatchDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;
            var now = DateTime.UtcNow;

            // Sama tingimus, mida kontrollitakse ennustuse tegemisel (MakePredictionCommandHandler)
            int? withoutPredictionOfUserId = request.OnlyWithoutMyPrediction ? currentUserId : (int?)null;

            var matches = await _matchRepository.ListUpcomingAsync(
                request.TournamentId, withoutPredictionOfUserId, now, request.Page, request.PageSize);

            var page = matches.Map(match => match.ToPublicMatchDto(now));

            var myPredictions = await _predictionRepository.ListByUserAndMatchesAsync(
                currentUserId, page.Results.Select(match => match.Id));
            page.Results.AttachMyPredictions(myPredictions);

            result.Value = page;

            return result;
        }
    }
}
