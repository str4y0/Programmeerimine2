using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja enda punktid, ennustuste arv ja koht edetabelis
    public class MyStatisticsQuery : IRequest<OperationResult<MyStatisticsDto>>
    {
    }
}
