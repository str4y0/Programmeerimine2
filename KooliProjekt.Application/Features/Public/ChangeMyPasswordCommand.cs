using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja vahetab oma parooli. Vana parooli peab teadma.
    public class ChangeMyPasswordCommand : IRequest<OperationResult>, ITransactional
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
