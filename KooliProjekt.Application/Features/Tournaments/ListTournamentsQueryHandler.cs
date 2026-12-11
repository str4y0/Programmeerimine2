using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class ListTournamentsQueryHandler : IRequestHandler<ListTournamentsQuery, OperationResult<PagedResult<TournamentListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListTournamentsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<TournamentListItemDto>>> Handle(ListTournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TournamentListItemDto>>();
            result.Value = PagedResult<TournamentListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda
            if (request.TeamId.HasValue && request.TeamId.Value <= 0)
            {
                return result;
            }

            if (request.MatchCountTo.HasValue && request.MatchCountTo.Value < 0)
            {
                return result;
            }

            if (request.MatchCountFrom.HasValue && request.MatchCountTo.HasValue &&
                request.MatchCountFrom.Value > request.MatchCountTo.Value)
            {
                return result;
            }

            // Turniir, kus pole mänge, ei saa sisaldada võistkonda ega vähemalt 1 mängu
            if (request.HasMatches == false &&
                (request.TeamId.HasValue || request.MatchCountFrom.GetValueOrDefault() > 0))
            {
                return result;
            }

            // Turniiril, kus on mänge, on vähemalt üks mäng (ka siis, kui otsitakse võistkonda)
            if ((request.HasMatches == true || request.TeamId.HasValue) && request.MatchCountTo == 0)
            {
                return result;
            }

            var query = _dbContext.Tournaments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(tournament => tournament.Name.Contains(name));
            }

            if (request.TeamId.HasValue)
            {
                var teamId = request.TeamId.Value;
                query = query.Where(tournament => _dbContext.Matches.Any(match =>
                    match.TournamentId == tournament.Id &&
                    (match.HomeTeamId == teamId || match.AwayTeamId == teamId)));
            }

            if (request.HasMatches.HasValue)
            {
                if (request.HasMatches.Value)
                {
                    query = query.Where(tournament => _dbContext.Matches.Any(match => match.TournamentId == tournament.Id));
                }
                else
                {
                    query = query.Where(tournament => !_dbContext.Matches.Any(match => match.TournamentId == tournament.Id));
                }
            }

            if (request.MatchCountFrom.HasValue)
            {
                var from = request.MatchCountFrom.Value;
                query = query.Where(tournament => _dbContext.Matches.Count(match => match.TournamentId == tournament.Id) >= from);
            }

            if (request.MatchCountTo.HasValue)
            {
                var to = request.MatchCountTo.Value;
                query = query.Where(tournament => _dbContext.Matches.Count(match => match.TournamentId == tournament.Id) <= to);
            }

            result.Value = await query
                .OrderBy(tournament => tournament.Name)
                .Select(tournament => new TournamentListItemDto
                {
                    Id = tournament.Id,
                    Name = tournament.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
