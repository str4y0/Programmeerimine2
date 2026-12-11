using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserListItemDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListUsersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<UserListItemDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserListItemDto>>();
            result.Value = PagedResult<UserListItemDto>.Empty(request.PageSize);

            // Tingimused, mille korral ei saa tulemusi olla, nii et andmebaasi pole vaja pöörduda
            if (request.Role.HasValue && !Enum.IsDefined(typeof(UserRole), request.Role.Value))
            {
                return result;
            }

            // Punktid ei saa olla negatiivsed
            if (request.TotalPointsTo.HasValue && request.TotalPointsTo.Value < 0)
            {
                return result;
            }

            if (request.TotalPointsFrom.HasValue && request.TotalPointsTo.HasValue &&
                request.TotalPointsFrom.Value > request.TotalPointsTo.Value)
            {
                return result;
            }

            // Kasutaja, kes pole ühtegi ennustust teinud, ei saa punkte
            if (request.HasPredictions == false && request.TotalPointsFrom.GetValueOrDefault() > 0)
            {
                return result;
            }

            var query = _dbContext.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(user => user.Name.Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var email = request.Email.Trim();
                query = query.Where(user => user.Email.Contains(email));
            }

            if (request.Role.HasValue)
            {
                var role = request.Role.Value;
                query = query.Where(user => user.Role == role);
            }

            if (request.IsAdmin.HasValue)
            {
                var isAdmin = request.IsAdmin.Value;
                query = query.Where(user => user.IsAdmin == isAdmin);
            }

            if (request.HasPredictions.HasValue)
            {
                if (request.HasPredictions.Value)
                {
                    query = query.Where(user => _dbContext.Predictions.Any(prediction => prediction.UserId == user.Id));
                }
                else
                {
                    query = query.Where(user => !_dbContext.Predictions.Any(prediction => prediction.UserId == user.Id));
                }
            }

            if (request.TotalPointsFrom.HasValue)
            {
                var pointsFrom = request.TotalPointsFrom.Value;
                query = query.Where(user => _dbContext.Predictions
                    .Where(prediction => prediction.UserId == user.Id)
                    .Sum(prediction => prediction.Points ?? 0) >= pointsFrom);
            }

            if (request.TotalPointsTo.HasValue)
            {
                var pointsTo = request.TotalPointsTo.Value;
                query = query.Where(user => _dbContext.Predictions
                    .Where(prediction => prediction.UserId == user.Id)
                    .Sum(prediction => prediction.Points ?? 0) <= pointsTo);
            }

            // NB! Teadlikult ei võeta kaasa PasswordHash'i ega e-posti
            result.Value = await query
                .OrderBy(user => user.Name)
                .ThenBy(user => user.Id)
                .Select(user => new UserListItemDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    TotalPoints = _dbContext.Predictions
                        .Where(prediction => prediction.UserId == user.Id)
                        .Sum(prediction => prediction.Points ?? 0)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
