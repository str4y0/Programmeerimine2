using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class SaveMatchCommandHandler : IRequestHandler<SaveMatchCommand, OperationResult>
    {
        private readonly IMatchRepository _matchRepository;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly IPredictionRepository _predictionRepository;

        public SaveMatchCommandHandler(
            IMatchRepository matchRepository,
            ITournamentRepository tournamentRepository,
            ITeamRepository teamRepository,
            IPredictionRepository predictionRepository)
        {
            _matchRepository = matchRepository;
            _tournamentRepository = tournamentRepository;
            _teamRepository = teamRepository;
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult> Handle(SaveMatchCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var tournament = await _tournamentRepository.GetByIdAsync(request.TournamentId);
            if (tournament == null)
            {
                return result.AddPropertyError("TournamentId", "Cannot find tournament with ID " + request.TournamentId);
            }

            if (request.HomeTeamId.HasValue)
            {
                var homeTeam = await _teamRepository.GetByIdAsync(request.HomeTeamId.Value);
                if (homeTeam == null)
                {
                    return result.AddPropertyError("HomeTeamId", "Cannot find team with ID " + request.HomeTeamId);
                }
            }

            if (request.AwayTeamId.HasValue)
            {
                var awayTeam = await _teamRepository.GetByIdAsync(request.AwayTeamId.Value);
                if (awayTeam == null)
                {
                    return result.AddPropertyError("AwayTeamId", "Cannot find team with ID " + request.AwayTeamId);
                }
            }

            Match match;

            if (request.Id == 0)
            {
                match = new Match();
            }
            else
            {
                match = await _matchRepository.GetByIdAsync(request.Id);
                if (match == null)
                {
                    return result.AddPropertyError("Id", "Cannot find match with ID " + request.Id);
                }
            }

            match.TournamentId = request.TournamentId;
            match.Stage = request.Stage;
            match.StartTime = request.StartTime;
            match.HomeTeamId = request.HomeTeamId;
            match.AwayTeamId = request.AwayTeamId;
            match.HomeTeamGoals = request.HomeTeamGoals;
            match.AwayTeamGoals = request.AwayTeamGoals;

            if (request.Id == 0)
            {
                // Uuel mängul ennustusi veel ei ole
                await _matchRepository.AddAsync(match);

                return result;
            }

            // Kui olemasoleva mängu tulemus sisestati või muutus, arvutatakse selle mängu ennustuste
            // punktid uuesti. Kui tulemus eemaldatakse, jäävad punktid tühjaks (null).
            var predictions = await _predictionRepository.ListByMatchAsync(match.Id);

            foreach (var prediction in predictions)
            {
                if (match.HomeTeamGoals.HasValue && match.AwayTeamGoals.HasValue)
                {
                    prediction.Points = PredictionScoring.Calculate(
                        prediction.HomeTeamGoals,
                        prediction.AwayTeamGoals,
                        match.HomeTeamGoals.Value,
                        match.AwayTeamGoals.Value);
                }
                else
                {
                    prediction.Points = null;
                }
            }

            // Salvestab nii mängu kui ka ennustuste muudatused (sama DbContext)
            await _matchRepository.UpdateAsync(match);

            return result;
        }
    }
}
