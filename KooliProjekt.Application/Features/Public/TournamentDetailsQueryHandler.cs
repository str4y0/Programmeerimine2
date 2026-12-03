using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class TournamentDetailsQueryHandler : IRequestHandler<TournamentDetailsQuery, OperationResult<PublicTournamentDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public TournamentDetailsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicTournamentDto>> Handle(TournamentDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicTournamentDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var now = DateTime.UtcNow;

            var tournament = await _dbContext.Tournaments
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .Select(item => new PublicTournamentDto
                {
                    Id = item.Id,
                    Name = item.Name
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (tournament == null)
            {
                return result;
            }

            tournament.Matches = await _dbContext.Matches
                .AsNoTracking()
                .Where(match => match.TournamentId == request.Id)
                .OrderBy(match => match.StartTime)
                .ThenBy(match => match.Id)
                .ToPublicMatchDto(now)
                .ToListAsync(cancellationToken);

            // Iga mängu juurde ainult sisseloginud kasutaja enda ennustus
            await _dbContext.AttachMyPredictionsAsync(tournament.Matches, userId.Value, cancellationToken);

            result.Value = tournament;

            return result;
        }
    }
}
