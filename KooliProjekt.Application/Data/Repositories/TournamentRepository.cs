using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TournamentRepository : BaseRepository<Tournament>, ITournamentRepository
    {
        public TournamentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Tournament>> ListAsync(int pageNumber, int pageSize)
        {
            return await SearchAsync(null, pageNumber, pageSize);
        }

        public async Task<PagedResult<Tournament>> SearchAsync(string search, int pageNumber, int pageSize)
        {
            var tournaments = DbContext.Tournaments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();
                tournaments = tournaments.Where(tournament => tournament.Name.Contains(text));
            }

            return await tournaments
                .OrderBy(tournament => tournament.Name)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
