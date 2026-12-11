using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class LeaderboardQueryHandler : IRequestHandler<LeaderboardQuery, OperationResult<PagedResult<LeaderboardItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public LeaderboardQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<LeaderboardItemDto>>> Handle(LeaderboardQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<LeaderboardItemDto>>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            result.Value = PagedResult<LeaderboardItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda.
            // Punkte ei saa olla alla 0
            if (request.TotalPointsTo.HasValue && request.TotalPointsTo.Value < 0)
            {
                return result;
            }

            if (request.TotalPointsFrom.HasValue && request.TotalPointsTo.HasValue &&
                request.TotalPointsFrom.Value > request.TotalPointsTo.Value)
            {
                return result;
            }

            // Kohad arvutatakse kõigi kasutajate peale, seejärel rakendatakse filtrid ja võetakse soovitud lehekülg.
            // Nii jääb osaleja koht samaks ka siis, kui filter teisi osalejaid välja peidab.
            var standings = await StandingsLoader.LoadAsync(_dbContext, cancellationToken);

            IEnumerable<Standing> filtered = standings;

            if (request.OnlyMe)
            {
                filtered = filtered.Where(standing => standing.UserId == currentUserId);
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                filtered = filtered.Where(standing => standing.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (request.TotalPointsFrom.HasValue)
            {
                var pointsFrom = request.TotalPointsFrom.Value;
                filtered = filtered.Where(standing => standing.TotalPoints >= pointsFrom);
            }

            if (request.TotalPointsTo.HasValue)
            {
                var pointsTo = request.TotalPointsTo.Value;
                filtered = filtered.Where(standing => standing.TotalPoints <= pointsTo);
            }

            var filteredList = filtered.ToList();

            var page = Math.Max(request.Page, 1);
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var paged = new PagedResult<LeaderboardItemDto>
            {
                CurrentPage = page,
                PageSize = pageSize,
                RowCount = filteredList.Count,
                PageCount = (int)Math.Ceiling((double)filteredList.Count / pageSize)
            };

            paged.Results = filteredList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(standing => new LeaderboardItemDto
                {
                    Rank = standing.Rank,
                    Name = standing.Name,
                    TotalPoints = standing.TotalPoints,
                    IsMe = standing.UserId == currentUserId
                })
                .ToList();

            result.Value = paged;

            return result;
        }
    }
}
