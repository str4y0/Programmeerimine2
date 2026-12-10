using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITournamentRepository : IBaseRepository<Tournament>
    {
        // Turniirid nime järgi otsides (tühi otsing = kõik turniirid)
        Task<PagedResult<Tournament>> SearchAsync(string search, int pageNumber, int pageSize);
    }
}
