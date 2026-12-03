using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Uue kasutaja registreerimine. Tulemuseks on uue kasutaja Id.
    // Roll ja admin-õigus ei tule kunagi kliendilt: registreerunu on alati tavaline osaleja.
    public class RegisterCommand : IRequest<OperationResult<int?>>, ITransactional
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
