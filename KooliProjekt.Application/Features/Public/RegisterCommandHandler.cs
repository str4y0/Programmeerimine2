using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int?>>
    {
        private readonly IUserRepository _userRepository;

        public RegisterCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<int?>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var email = request.Email.Trim();

            var emailTaken = await _userRepository.IsEmailTakenAsync(email);
            if (emailTaken)
            {
                return result.AddPropertyError("Email", PublicMessages.EmailTaken);
            }

            // Registreerunu on alati tavaline osaleja, mitte admin
            var user = new User
            {
                Name = request.Name.Trim(),
                Email = email,
                PasswordHash = PasswordHelper.Hash(request.Password),
                Role = UserRole.Participant,
                IsAdmin = false
            };

            try
            {
                await _userRepository.AddAsync(user);
            }
            catch (DbUpdateException)
            {
                // Kaks samaaegset registreerimist sama e-postiga: unikaalne indeks ei lase teist salvestada
                return result.AddPropertyError("Email", PublicMessages.EmailTaken);
            }

            result.Value = user.Id;

            return result;
        }
    }
}
