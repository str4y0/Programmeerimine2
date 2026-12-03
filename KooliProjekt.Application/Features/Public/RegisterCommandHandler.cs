using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, OperationResult<int?>>
    {
        private readonly ApplicationDbContext _dbContext;

        public RegisterCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<int?>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var email = request.Email.Trim();

            var emailTaken = await _dbContext.Users
                .AnyAsync(item => item.Email == email, cancellationToken);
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

            _dbContext.Users.Add(user);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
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
