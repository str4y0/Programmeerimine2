using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class SaveTeamCommandHandler : IRequestHandler<SaveTeamCommand, OperationResult>
    {
        private readonly ITeamRepository _teamRepository;

        public SaveTeamCommandHandler(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<OperationResult> Handle(SaveTeamCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Team item;

            if (request.Id == 0)
            {
                item = new Team();
            }
            else
            {
                item = await _teamRepository.GetByIdAsync(request.Id);
                if (item == null)
                {
                    return result.AddPropertyError("Id", "Cannot find team with ID " + request.Id);
                }
            }

            item.Name = request.Name;

            if (request.Id == 0)
            {
                await _teamRepository.AddAsync(item);
            }
            else
            {
                await _teamRepository.UpdateAsync(item);
            }

            return result;
        }
    }
}
