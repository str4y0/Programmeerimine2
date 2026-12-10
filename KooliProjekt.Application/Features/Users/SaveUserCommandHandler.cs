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

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;

        public SaveUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            User user;

            if (request.Id == 0)
            {
                if (string.IsNullOrEmpty(request.Password))
                {
                    return result.AddPropertyError("Password", "Password is required for a new user");
                }

                user = new User();
            }
            else
            {
                user = await _userRepository.GetByIdAsync(request.Id);
                if (user == null)
                {
                    return result.AddPropertyError("Id", "Cannot find user with ID " + request.Id);
                }
            }

            user.Name = request.Name;
            user.Email = request.Email;
            user.Role = request.Role;
            user.IsAdmin = request.IsAdmin;

            // Olemasoleva kasutaja puhul jääb parool samaks, kui uut ei anta
            if (!string.IsNullOrEmpty(request.Password))
            {
                user.PasswordHash = PasswordHelper.Hash(request.Password);
            }

            if (request.Id == 0)
            {
                await _userRepository.AddAsync(user);
            }
            else
            {
                await _userRepository.UpdateAsync(user);
            }

            return result;
        }
    }
}
