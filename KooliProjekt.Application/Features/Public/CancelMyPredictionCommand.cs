using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja tühistab oma ennustuse (kuni mängu alguseni).
    // Pärast mängu algust ennustust ei kustutata, et punktid ja ajalugu säiliksid.
    public class CancelMyPredictionCommand : IRequest<OperationResult>, ITransactional
    {
        public int PredictionId { get; set; }
    }
}
