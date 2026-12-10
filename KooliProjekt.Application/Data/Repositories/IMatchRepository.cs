using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IMatchRepository : IBaseRepository<Match>
    {
        // Ühe turniiri mängud (koos turniiri ja võistkondadega), alguse aja järjekorras
        Task<List<Match>> ListByTournamentAsync(int tournamentId);

        // Mängud, millele saab veel ennustust teha: mõlemad võistkonnad teada ja mäng pole alanud.
        // withoutPredictionOfUserId: kui antud, jäetakse välja mängud, millele see kasutaja on juba ennustanud.
        Task<PagedResult<Match>> ListUpcomingAsync(
            int? tournamentId,
            int? withoutPredictionOfUserId,
            DateTime now,
            int pageNumber,
            int pageSize);

        // Kas võistkond on mõnes mängus kasutusel (kodu- või külalisvõistkonnana)
        Task<bool> IsTeamUsedAsync(int teamId);
    }
}
