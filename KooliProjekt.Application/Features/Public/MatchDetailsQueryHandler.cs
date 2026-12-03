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
    public class MatchDetailsQueryHandler : IRequestHandler<MatchDetailsQuery, OperationResult<PublicMatchDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MatchDetailsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PublicMatchDto>> Handle(MatchDetailsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PublicMatchDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var now = DateTime.UtcNow;

            var match = await _dbContext.Matches
                .AsNoTracking()
                .Where(item => item.Id == request.Id)
                .ToPublicMatchDto(now)
                .FirstOrDefaultAsync(cancellationToken);

            if (match == null)
            {
                return result;
            }

            await _dbContext.AttachMyPredictionsAsync(new[] { match }, userId.Value, cancellationToken);

            result.Value = match;

            return result;
        }
    }
}
