using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Üks sisseloginud kasutaja enda ennustus. Teise kasutaja ennustust ei leita (vastus 404).
    public class MyPredictionQuery : IRequest<OperationResult<MyPredictionDto>>
    {
        public int Id { get; set; }
    }
}
