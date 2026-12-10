using System.Collections.Generic;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        // Kõik kasutajad (ilma lehekülgedeta), nt edetabeli jaoks
        Task<List<User>> ListAllAsync();

        Task<User> GetByEmailAsync(string email);

        // Kas e-post on juba kasutusel. exceptUserId = kasutaja, keda ei arvestata (0 = ei jäeta kedagi välja)
        Task<bool> IsEmailTakenAsync(string email, int exceptUserId = 0);
    }
}
