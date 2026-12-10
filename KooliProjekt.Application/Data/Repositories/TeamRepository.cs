using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TeamRepository : BaseRepository<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Team>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Teams
                .AsNoTracking()
                .OrderBy(team => team.Name)
                .GetPagedAsync(pageNumber, pageSize);
        }
    }
}
