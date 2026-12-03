using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Ühe mängu andmed koos sisseloginud kasutaja enda ennustusega
    public class MatchDetailsQuery : IRequest<OperationResult<PublicMatchDto>>
    {
        public int Id { get; set; }
    }
}
