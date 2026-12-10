using System;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        public ApplicationDbContext DbContext { get; private set; }

        public BaseRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await DbContext.AddAsync(entity);
            await SaveChangesAsync(entity);
            return entity;
        }

        public virtual async Task DeleteAsync(int id)
        {
            var entity = await DbContext.FindAsync<T>(id);
            if (entity != null)
            {
                DbContext.Remove(entity);
                await DbContext.SaveChangesAsync();
            }
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await DbContext.FindAsync<T>(id);
        }

        public virtual async Task<PagedResult<T>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Set<T>().AsNoTracking().GetPagedAsync(pageNumber, pageSize);
        }

        public virtual async Task UpdateAsync(T entity)
        {
            // Kui objekt on juba DbContexti poolt jälgitud (nt GetByIdAsync'ist tulnud),
            // piisab SaveChanges'ist. Update() on vaja ainult lahtiühendatud objekti jaoks.
            if (DbContext.Entry(entity).State == EntityState.Detached)
            {
                DbContext.Update(entity);
            }

            await SaveChangesAsync(entity);
        }

        // Kui salvestamine ebaõnnestub (nt unikaalse indeksi rikkumine), lõpetame objekti jälgimise.
        // Muidu proovib UnitOfWork.Commit() sama ebaõnnestunud muudatust uuesti salvestada.
        private async Task SaveChangesAsync(T entity)
        {
            try
            {
                await DbContext.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                DbContext.Entry(entity).State = EntityState.Detached;
                throw;
            }
        }
    }
}
