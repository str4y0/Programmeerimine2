using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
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

            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null)
            {
                return result.AddError(PublicMessages.UserNotFound);
            }

            var email = request.Email.Trim();

            // E-post peab jääma unikaalseks: teise kasutaja e-posti ei tohi võtta
            var emailTaken = await _userRepository.IsEmailTakenAsync(email, currentUserId);
            if (emailTaken)
            {
                return result.AddPropertyError("Email", PublicMessages.EmailTaken);
            }

            user.Name = request.Name.Trim();
            user.Email = email;

            try
            {
                await _userRepository.UpdateAsync(user);
            }
            catch (DbUpdateException)
            {
                return result.AddPropertyError("Email", PublicMessages.EmailTaken);
            }

            return result;
        }
    }
}
