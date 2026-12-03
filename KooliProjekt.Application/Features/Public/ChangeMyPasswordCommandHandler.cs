using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPasswordCommandHandler : IRequestHandler<ChangeMyPasswordCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public ChangeMyPasswordCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(ChangeMyPasswordCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.UserId();
            if (userId == null)
            {
                return result.AddError(PublicMessages.NotSignedIn);
            }

            var currentUserId = userId.Value;

            var user = await _dbContext.Users
                .Where(item => item.Id == currentUserId)
                .FirstOrDefaultAsync(cancellationToken);
            if (user == null)
            {
                return result.AddError(PublicMessages.UserNotFound);
            }

            if (!PasswordHelper.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return result.AddPropertyError("CurrentPassword", "Current password is incorrect.");
            }

            user.PasswordHash = PasswordHelper.Hash(request.NewPassword);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
