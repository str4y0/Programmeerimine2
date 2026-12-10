using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteTeamCommandHandler : IRequestHandler<DeleteTeamCommand, OperationResult>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IMatchRepository _matchRepository;
        private readonly IFileClient _fileClient;

        public DeleteTeamCommandHandler(
            ITeamRepository teamRepository,
            IMatchRepository matchRepository,
            IFileClient fileClient)
        {
            _teamRepository = teamRepository;
            _matchRepository = matchRepository;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            // Mängu võõrvõtmel Teams'i suunas pole kaskaadkustutamist,
            // seega tiimi, mis on mängudes kasutusel, kustutada ei saa
            var inUse = await _matchRepository.IsTeamUsedAsync(request.Id);
            if (inUse)
            {
                return result.AddPropertyError("Id", "Team is used in matches and cannot be deleted");
            }

            var team = await _teamRepository.GetByIdAsync(request.Id);
            if (team == null)
            {
                return result.AddPropertyError("Id", "Cannot find team with ID " + request.Id);
            }

            await _teamRepository.DeleteAsync(request.Id);

            // Kustutatud võistkonna failid ei tohi kettale alles jääda.
            // Failid kustutame alles pärast andmebaasist kustutamist: kui andmebaasi
            // kustutamine ebaõnnestub, jäävad failid alles.
            var fileStore = FileStore.ForTeam(request.Id);
            var fileNames = await _fileClient.List(fileStore);
            foreach (var fileName in fileNames)
            {
                await _fileClient.Delete(fileName, fileStore);
            }

            return result;
        }
    }
}
