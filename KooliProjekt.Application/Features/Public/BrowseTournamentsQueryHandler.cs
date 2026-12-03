using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class BrowseTournamentsQueryHandler : IRequestHandler<BrowseTournamentsQuery, OperationResult<PagedResult<TournamentListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public BrowseTournamentsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<TournamentListItemDto>>> Handle(BrowseTournamentsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TournamentListItemDto>>();

            var tournaments = _dbContext.Tournaments.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                tournaments = tournaments.Where(tournament => tournament.Name.Contains(search));
            }

            result.Value = await tournaments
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
