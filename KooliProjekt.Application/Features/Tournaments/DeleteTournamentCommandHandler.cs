using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Tournaments
{
    public class DeleteTournamentCommandHandler : IRequestHandler<DeleteTournamentCommand, OperationResult>
    {
        private readonly ITournamentRepository _tournamentRepository;

        public DeleteTournamentCommandHandler(ITournamentRepository tournamentRepository)
        {
            _tournamentRepository = tournamentRepository;
        }

        public async Task<OperationResult> Handle(DeleteTournamentCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            // Turniiri mängud kustuvad andmebaasis kaskaadina. Turniiri, mille mängudele on
            // ennustusi tehtud, ei saa kustutada (vt. DeleteTournamentCommandValidator)

            var tournament = await _tournamentRepository.GetByIdAsync(request.Id);
            if (tournament == null)
            {
                return result.AddPropertyError("Id", "Cannot find tournament with ID " + request.Id);
            }

            await _tournamentRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}
