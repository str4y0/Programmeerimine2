using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    // Edetabel: kõigi osalejate nimed ja punktid (avalik info). Teiste ennustusi ja e-posti ei näidata.
    // Koht (Rank) arvutatakse alati kõigi osalejate peale, filtrid ei muuda kohti.
    public class LeaderboardQuery : IRequest<OperationResult<PagedResult<LeaderboardItemDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // Otsing osaleja nime seest
        public string Name { get; set; }

        // Vahemik: osaleja punktide summa
        public int? TotalPointsFrom { get; set; }
        public int? TotalPointsTo { get; set; }

        // Erijuht: true = näita ainult mind ennast
        public bool OnlyMe { get; set; }
    }
}
