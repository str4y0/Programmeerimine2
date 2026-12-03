using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Matches
{
    public class SaveMatchCommandHandler : IRequestHandler<SaveMatchCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public SaveMatchCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(SaveMatchCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var tournamentExists = await _dbContext.Tournaments
                .AnyAsync(tournament => tournament.Id == request.TournamentId, cancellationToken);
            if (!tournamentExists)
            {
                return result.AddPropertyError("TournamentId", "Cannot find tournament with ID " + request.TournamentId);
            }

            if (request.HomeTeamId.HasValue)
            {
                var homeTeamExists = await _dbContext.Teams
                    .AnyAsync(team => team.Id == request.HomeTeamId.Value, cancellationToken);
                if (!homeTeamExists)
                {
                    return result.AddPropertyError("HomeTeamId", "Cannot find team with ID " + request.HomeTeamId);
                }
            }

            if (request.AwayTeamId.HasValue)
            {
                var awayTeamExists = await _dbContext.Teams
                    .AnyAsync(team => team.Id == request.AwayTeamId.Value, cancellationToken);
                if (!awayTeamExists)
                {
                    return result.AddPropertyError("AwayTeamId", "Cannot find team with ID " + request.AwayTeamId);
                }
            }

            Match match;

            if (request.Id == 0)
            {
                match = new Match();
                _dbContext.Matches.Add(match);
            }
            else
            {
                match = await _dbContext.Matches.FindAsync(new object[] { request.Id }, cancellationToken);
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

            // Kui olemasoleva mängu tulemus sisestati või muutus, arvutatakse selle mängu ennustuste
            // punktid uuesti. Kui tulemus eemaldatakse, jäävad punktid tühjaks (null).
            // Uuel mängul ennustusi veel ei ole.
            if (request.Id != 0)
            {
                var predictions = await _dbContext.Predictions
                    .Where(prediction => prediction.MatchId == match.Id)
                    .ToListAsync(cancellationToken);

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
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
