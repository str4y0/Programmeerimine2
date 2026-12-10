using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class TeamFlagQueryHandler : IRequestHandler<TeamFlagQuery, OperationResult<FileDto>>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IFileClient _fileClient;

        public TeamFlagQueryHandler(ITeamRepository teamRepository, IFileClient fileClient)
        {
            _teamRepository = teamRepository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<FileDto>> Handle(TeamFlagQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<FileDto>();

            var team = await _teamRepository.GetByIdAsync(request.TeamId);
            if (team == null)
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
