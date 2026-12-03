using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Sisseloginud kasutaja enda ennustused (ennustuste ajalugu). Filter: All, Upcoming, Past.
    public class MyPredictionsQuery : IRequest<OperationResult<PagedResult<MyPredictionDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public MyPredictionsFilter Filter { get; set; }
    }
}
