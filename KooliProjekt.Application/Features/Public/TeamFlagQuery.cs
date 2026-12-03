using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Võistkonna lipp/logo (esimene võistkonna juurde laetud fail). Avalik info.
    public class TeamFlagQuery : IRequest<OperationResult<FileDto>>
    {
        public int TeamId { get; set; }
    }
}
