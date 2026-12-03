using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class TeamFlagQueryHandler : IRequestHandler<TeamFlagQuery, OperationResult<FileDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public TeamFlagQueryHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<FileDto>> Handle(TeamFlagQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<FileDto>();

            var teamExists = await _dbContext.Teams
                .AnyAsync(team => team.Id == request.TeamId, cancellationToken);
            if (!teamExists)
            {
                return result;
            }

            var fileStore = FileStore.ForTeam(request.TeamId);
            var fileNames = await _fileClient.List(fileStore);
            var fileName = fileNames.FirstOrDefault();

            // Võistkonnal pole lippu: Value jääb tühjaks ja kontroller tagastab 404
            if (fileName == null)
            {
                return result;
            }

            var stream = await _fileClient.Get(fileName, fileStore);
            if (stream != null)
            {
                result.Value = new FileDto
                {
                    FileName = fileName,
                    Content = stream
                };
            }

            return result;
        }
    }
}
