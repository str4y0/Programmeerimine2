using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Ühe turniiri mängud koos sisseloginud kasutaja enda ennustustega
    public class TournamentDetailsQuery : IRequest<OperationResult<PublicTournamentDto>>
    {
        public int Id { get; set; }
    }
}
