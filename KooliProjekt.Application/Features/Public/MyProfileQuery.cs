using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja enda profiil. Kasutajat ei anta kliendilt, see tuvastatakse tokenist.
    public class MyProfileQuery : IRequest<OperationResult<MyProfileDto>>
    {
    }
}
