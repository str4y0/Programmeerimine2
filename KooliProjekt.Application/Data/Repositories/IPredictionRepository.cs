using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPredictionRepository : IBaseRepository<Prediction>
    {
        // Kasutaja enda ennustus (koos mängu andmetega). null, kui ennustus puudub või kuulub teisele kasutajale.
        Task<Prediction> GetByIdForUserAsync(int id, int userId);

        // Kõik kasutaja ennustused (koos mängu andmetega), uuemad enne
        Task<List<Prediction>> ListAllByUserAsync(int userId);

        // Kasutaja ennustused lehekülgedena. upcomingMatches: null = kõik ennustused,
        // true = ainult mängud, mis pole veel alanud, false = ainult alanud või lõppenud mängud.
        Task<PagedResult<Prediction>> ListByUserAsync(int userId, bool? upcomingMatches, DateTime now, int pageNumber, int pageSize);

        // Ühe mängu kõik ennustused (jälgitavad, et punkte saaks muuta)
        Task<List<Prediction>> ListByMatchAsync(int matchId);

        // Kasutaja ennustused antud mängudele
        Task<List<Prediction>> ListByUserAndMatchesAsync(int userId, IEnumerable<int> matchIds);

        Task<int> CountByMatchAsync(int matchId);

        Task<bool> ExistsAsync(int userId, int matchId);

        // Kasutaja ennustuste punktid (null = mäng pole veel punkte andnud)
        Task<List<int?>> ListPointsByUserAsync(int userId);

        // Punktide summa kasutaja kohta. userIds = null annab kõik kasutajad, kellel on ennustusi.
        // Kasutajat, kellel ennustusi pole, tulemuses ei ole (tema punktid on 0).
        Task<Dictionary<int, int>> GetTotalPointsByUserAsync(IEnumerable<int> userIds = null);
    }
}
