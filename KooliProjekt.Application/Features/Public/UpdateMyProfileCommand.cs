using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja muudab oma nime ja e-posti.
    // Id, Role ja IsAdmin puuduvad meelega: kasutaja ei saa muuta ei teist kasutajat ega oma õigusi.
    public class UpdateMyProfileCommand : IRequest<OperationResult>, ITransactional
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
