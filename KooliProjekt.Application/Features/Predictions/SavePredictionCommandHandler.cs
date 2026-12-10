using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class SavePredictionCommandHandler : IRequestHandler<SavePredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserRepository _userRepository;
        private readonly IMatchRepository _matchRepository;

        public SavePredictionCommandHandler(
            IPredictionRepository predictionRepository,
            IUserRepository userRepository,
            IMatchRepository matchRepository)
        {
            _predictionRepository = predictionRepository;
            _userRepository = userRepository;
            _matchRepository = matchRepository;
        }

        public async Task<OperationResult> Handle(SavePredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }

            var match = await _matchRepository.GetByIdAsync(request.MatchId);
            if (match == null)
            {
                return result.AddPropertyError("MatchId", "Cannot find match with ID " + request.MatchId);
            }

            Prediction prediction;

            if (request.Id == 0)
            {
                prediction = new Prediction
                {
                    PredictedAt = DateTime.UtcNow
                };
            }
            else
            {
                prediction = await _predictionRepository.GetByIdAsync(request.Id);
                if (prediction == null)
                {
                    return result.AddPropertyError("Id", "Cannot find prediction with ID " + request.Id);
                }
            }

            // PredictedAt ja Points ei tule kliendilt: aja paneb server, punktid arvutatakse hiljem
            prediction.UserId = request.UserId;
            prediction.MatchId = request.MatchId;
            prediction.HomeTeamGoals = request.HomeTeamGoals;
            prediction.AwayTeamGoals = request.AwayTeamGoals;

            if (request.Id == 0)
            {
                await _predictionRepository.AddAsync(prediction);
            }
            else
            {
                await _predictionRepository.UpdateAsync(prediction);
            }

            return result;
        }
    }
}
