using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<User>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Users
                .AsNoTracking()
                .OrderBy(user => user.Name)
                .ThenBy(user => user.Id)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<List<User>> ListAllAsync()
        {
            return await DbContext.Users
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await DbContext.Users
                .FirstOrDefaultAsync(user => user.Email == email);
        }

        public async Task<bool> IsEmailTakenAsync(string email, int exceptUserId = 0)
        {
            return await DbContext.Users
                .AnyAsync(user => user.Email == email && user.Id != exceptUserId);
        }
    }
}
