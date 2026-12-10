using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Claims;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Authentication.Jwt;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Authentication
{
    public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
    {
        private const string InvalidCredentialsError = "Invalid e-mail or password.";
        private const string AdminRole = "Admin";

        private readonly IUserRepository _userRepository;
        private readonly JwtTokenBuilder _tokenBuilder;

        public AuthenticateCommandHandler(IUserRepository userRepository, JwtTokenBuilder tokenBuilder)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _tokenBuilder = tokenBuilder ?? throw new ArgumentNullException(nameof(tokenBuilder));
        }

        public async Task<OperationResult<string>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var response = new OperationResult<string>();
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null ||
                string.IsNullOrEmpty(request.Password) ||
                !PasswordHelper.Verify(request.Password, user.PasswordHash))
            {
                response.AddError(InvalidCredentialsError);

                return response;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Email)
            };

            // Administraatoril on lisaks Role claim väärtusega "Admin"
            if (user.IsAdmin)
            {
                claims.Add(new Claim(ClaimTypes.Role, AdminRole));
            }

            response.Value = _tokenBuilder.GenerateToken(claims.ToArray());

            return response;
        }
    }
}
