using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<MyProfileDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(IUserRepository userRepository, IUserProvider userProvider)
        {
            _userRepository = userRepository;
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

            var user = await _userRepository.GetByIdAsync(currentUserId);
            if (user == null)
            {
                return result;
            }

            // NB! PasswordHash'i ei võeta kaasa
            result.Value = new MyProfileDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                IsAdmin = user.IsAdmin
            };

            return result;
        }
    }
}
