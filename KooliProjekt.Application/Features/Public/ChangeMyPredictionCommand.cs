using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja muudab oma ennustuse väravaid (kuni mängu alguseni).
    // Teise kasutaja ennustust ei saa muuta: seda ei leita kasutaja enda ennustuste hulgast.
    public class ChangeMyPredictionCommand : IRequest<OperationResult>, ITransactional
    {
        public int PredictionId { get; set; }
        public int HomeTeamGoals { get; set; }
        public int AwayTeamGoals { get; set; }
    }
}
