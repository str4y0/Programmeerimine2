using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyStatisticsQueryHandler : IRequestHandler<MyStatisticsQuery, OperationResult<MyStatisticsDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public MyStatisticsQueryHandler(
            IUserRepository userRepository,
            IPredictionRepository predictionRepository,
            IUserProvider userProvider)
        {
            _userRepository = userRepository;
            _predictionRepository = predictionRepository;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<MyStatisticsDto>> Handle(MyStatisticsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MyStatisticsDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            // Ainult sisseloginud kasutaja enda ennustuste punktid (null = mäng pole veel punkte andnud)
            var points = await _predictionRepository.ListPointsByUserAsync(currentUserId);

            var standings = await StandingsLoader.LoadAsync(_userRepository, _predictionRepository);
            var myStanding = standings.FirstOrDefault(standing => standing.UserId == currentUserId);

            result.Value = new MyStatisticsDto
            {
                TotalPoints = points.Sum(item => item ?? 0),
                PredictionsMade = points.Count,
                PredictionsScored = points.Count(item => item.HasValue),
                ExactScores = points.Count(item => item == PredictionScoring.ExactScorePoints),
                CorrectOutcomes = points.Count(item => item == PredictionScoring.CorrectOutcomePoints),
                Rank = myStanding?.Rank,
                ParticipantCount = standings.Count
            };

            return result;
        }
    }
}
