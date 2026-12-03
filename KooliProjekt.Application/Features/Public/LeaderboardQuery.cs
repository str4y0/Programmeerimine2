using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Edetabel: kõigi osalejate nimed ja punktid (avalik info). Teiste ennustusi ja e-posti ei näidata.
    public class LeaderboardQuery : IRequest<OperationResult<PagedResult<LeaderboardItemDto>>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
