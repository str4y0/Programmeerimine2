using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class ChangeMyPasswordCommandHandler : IRequestHandler<ChangeMyPasswordCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public ChangeMyPasswordCommandHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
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

            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null)
            {
                return result.AddError(PublicMessages.UserNotFound);
            }

            if (!PasswordHelper.Verify(request.CurrentPassword, user.PasswordHash))
            {
                return result.AddPropertyError("CurrentPassword", "Current password is incorrect.");
            }

            user.PasswordHash = PasswordHelper.Hash(request.NewPassword);

            await _userRepository.UpdateAsync(user);

            return result;
        }
    }
}
