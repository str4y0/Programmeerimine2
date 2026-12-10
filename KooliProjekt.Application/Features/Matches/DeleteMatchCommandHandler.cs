using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Matches
{
    public class DeleteMatchCommandHandler : IRequestHandler<DeleteMatchCommand, OperationResult>
    {
        private readonly IMatchRepository _matchRepository;

        public DeleteMatchCommandHandler(IMatchRepository matchRepository)
        {
            _matchRepository = matchRepository;
        }

        public async Task<OperationResult> Handle(DeleteMatchCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            // Mängu, millele on ennustusi tehtud, ei saa kustutada (vt. DeleteMatchCommandValidator)

            var match = await _matchRepository.GetByIdAsync(request.Id);
            if (match == null)
            {
                return result.AddPropertyError("Id", "Cannot find match with ID " + request.Id);
            }

            await _matchRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}
