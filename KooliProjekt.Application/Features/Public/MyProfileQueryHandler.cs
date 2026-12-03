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
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<MyProfileDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<MyProfileDto>> Handle(MyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MyProfileDto>();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            // NB! PasswordHash'i ei võeta kaasa
            result.Value = await _dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == currentUserId)
                .Select(user => new MyProfileDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    IsAdmin = user.IsAdmin
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
