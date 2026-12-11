using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler : IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListTeamsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TeamDto>>();
            result.Value = PagedResult<TeamDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda
            if (request.TournamentId.HasValue && request.TournamentId.Value <= 0)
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

            // Võistkond, kes ei osale ühestki mängust, ei saa osaleda ka turniiril ega mängida vähemalt 1 mängu
            if (request.HasMatches == false &&
                (request.TournamentId.HasValue || request.MatchCountFrom.GetValueOrDefault() > 0))
            {
                return result;
            }

            // Võistkond, kes osaleb mängudes, on vähemalt ühes mängus
            if ((request.HasMatches == true || request.TournamentId.HasValue) && request.MatchCountTo == 0)
            {
                return result;
            }

            var query = _dbContext.Teams.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(team => team.Name.Contains(name));
            }

            if (request.TournamentId.HasValue)
            {
                var tournamentId = request.TournamentId.Value;
                query = query.Where(team => _dbContext.Matches.Any(match =>
                    match.TournamentId == tournamentId &&
                    (match.HomeTeamId == team.Id || match.AwayTeamId == team.Id)));
            }

            if (request.HasMatches.HasValue)
            {
                if (request.HasMatches.Value)
                {
                    query = query.Where(team => _dbContext.Matches.Any(match =>
                        match.HomeTeamId == team.Id || match.AwayTeamId == team.Id));
                }
                else
                {
                    query = query.Where(team => !_dbContext.Matches.Any(match =>
                        match.HomeTeamId == team.Id || match.AwayTeamId == team.Id));
                }
            }

            if (request.MatchCountFrom.HasValue)
            {
                var from = request.MatchCountFrom.Value;
                query = query.Where(team => _dbContext.Matches.Count(match =>
                    match.HomeTeamId == team.Id || match.AwayTeamId == team.Id) >= from);
            }

            if (request.MatchCountTo.HasValue)
            {
                var to = request.MatchCountTo.Value;
                query = query.Where(team => _dbContext.Matches.Count(match =>
                    match.HomeTeamId == team.Id || match.AwayTeamId == team.Id) <= to);
            }

            result.Value = await query
                .OrderBy(team => team.Name)
                .Select(team => new TeamDto
                {
                    Id = team.Id,
                    Name = team.Name
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
