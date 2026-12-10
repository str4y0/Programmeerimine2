using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserListItemDto>>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPredictionRepository _predictionRepository;

        public ListUsersQueryHandler(IUserRepository userRepository, IPredictionRepository predictionRepository)
        {
            _userRepository = userRepository;
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult<PagedResult<UserListItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserListItemDto>>();

            var users = await _userRepository.ListAsync(request.Page, request.PageSize);

            // Punktid ainult selle lehekülje kasutajatele
            var userIds = users.Results.Select(user => user.Id).ToList();
            var totalPoints = await _predictionRepository.GetTotalPointsByUserAsync(userIds);

            // NB! Teadlikult ei võeta kaasa PasswordHash'i ega e-posti
            result.Value = users.Map(user => new UserListItemDto
            {
                Id = user.Id,
                Name = user.Name,
                TotalPoints = totalPoints.TryGetValue(user.Id, out var points) ? points : 0
            });

            return result;
        }
    }
}
