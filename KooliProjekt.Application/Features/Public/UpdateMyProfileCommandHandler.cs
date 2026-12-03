using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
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

            var email = request.Email.Trim();

            // E-post peab jääma unikaalseks: teise kasutaja e-posti ei tohi võtta
            var emailTaken = await _dbContext.Users
                .AnyAsync(item => item.Email == email && item.Id != currentUserId, cancellationToken);
            if (emailTaken)
            {
                return result.AddPropertyError("Email", PublicMessages.EmailTaken);
            }

            user.Name = request.Name.Trim();
            user.Email = email;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                return result.AddPropertyError("Email", PublicMessages.EmailTaken);
            }

            return result;
        }
    }
}
