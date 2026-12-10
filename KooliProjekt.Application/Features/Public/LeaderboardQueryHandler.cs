using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class LeaderboardQueryHandler : IRequestHandler<LeaderboardQuery, OperationResult<PagedResult<LeaderboardItemDto>>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPredictionRepository _predictionRepository;
        private readonly IUserProvider _userProvider;

        public LeaderboardQueryHandler(
            IUserRepository userRepository,
            IPredictionRepository predictionRepository,
            IUserProvider userProvider)
        {
            _userRepository = userRepository;
            _predictionRepository = predictionRepository;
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

            // Kohad arvutatakse kõigi kasutajate peale, seejärel võetakse soovitud lehekülg
            var standings = await StandingsLoader.LoadAsync(_userRepository, _predictionRepository);

            var page = Math.Max(request.Page, 1);
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;

            var paged = new PagedResult<LeaderboardItemDto>
            {
                CurrentPage = page,
                PageSize = pageSize,
                RowCount = standings.Count,
                PageCount = (int)Math.Ceiling((double)standings.Count / pageSize)
            };

            paged.Results = standings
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
