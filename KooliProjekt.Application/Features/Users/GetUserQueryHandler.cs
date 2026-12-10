using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPredictionRepository _predictionRepository;

        public GetUserQueryHandler(IUserRepository userRepository, IPredictionRepository predictionRepository)
        {
            _userRepository = userRepository;
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult<UserDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<UserDto>();

            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
            {
                return result;
            }

            // Kasutaja ennustused eraldi päringuga
            var predictions = await _predictionRepository.ListAllByUserAsync(request.Id);

            // NB! Teadlikult ei võeta kaasa PasswordHash'i ega e-posti
            var dto = new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Role = user.Role,
                Predictions = predictions.Select(prediction => new UserPredictionDto
                {
                    Id = prediction.Id,
                    MatchId = prediction.MatchId,
                    TournamentName = prediction.Match.Tournament.Name,
                    Stage = prediction.Match.Stage,
                    HomeTeamName = prediction.Match.HomeTeam?.Name,
                    AwayTeamName = prediction.Match.AwayTeam?.Name,
                    PredictedHomeGoals = prediction.HomeTeamGoals,
                    PredictedAwayGoals = prediction.AwayTeamGoals,
                    Points = prediction.Points,
                    PredictedAt = prediction.PredictedAt
                }).ToList()
            };

            dto.TotalPoints = dto.Predictions.Sum(prediction => prediction.Points ?? 0);

            result.Value = dto;

            return result;
        }
    }
}
