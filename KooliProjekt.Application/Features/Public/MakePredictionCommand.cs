using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja teeb ennustuse mängule. Tulemuseks on uue ennustuse Id.
    // UserId puudub meelega: ennustus tehakse alati tokeni omaniku nimel.
    // Ühele mängule saab teha ühe ennustuse (muutmiseks on ChangeMyPredictionCommand).
    public class MakePredictionCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public int MatchId { get; set; }
        public int HomeTeamGoals { get; set; }
        public int AwayTeamGoals { get; set; }
    }
}
