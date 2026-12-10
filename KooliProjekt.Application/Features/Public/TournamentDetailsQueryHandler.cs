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
    public class TournamentDetailsQueryHandler : IRequestHandler<TournamentDetailsQuery, OperationResult<PublicTournamentDto>>
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public TournamentDetailsQueryHandler(
            ITournamentRepository tournamentRepository,
            IMatchRepository matchRepository,
            IPredictionRepository predictionRepository,
            IUserProvider userProvider)
        {
            _tournamentRepository = tournamentRepository;
            _matchRepository = matchRepository;
            _predictionRepository = predictionRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicTournamentDto>> Handle(TournamentDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicTournamentDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var now = DateTime.UtcNow;

            var tournament = await _tournamentRepository.GetByIdAsync(request.Id);
            if (tournament == null)
            {
                return result;
            }

            var matches = await _matchRepository.ListByTournamentAsync(request.Id);

            var dto = new PublicTournamentDto
            {
                Id = tournament.Id,
                Name = tournament.Name,
                Matches = matches.Select(match => match.ToPublicMatchDto(now)).ToList()
            };

            // Iga mängu juurde ainult sisseloginud kasutaja enda ennustus
            var myPredictions = await _predictionRepository.ListByUserAndMatchesAsync(
                userId.Value, dto.Matches.Select(match => match.Id));
            dto.Matches.AttachMyPredictions(myPredictions);

            result.Value = dto;

            return result;
        }
    }
}
