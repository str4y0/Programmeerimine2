using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetTeamQueryHandler : IRequestHandler<GetTeamQuery, OperationResult<TeamDto>>
    {
        private readonly ITeamRepository _teamRepository;

        public GetTeamQueryHandler(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<OperationResult<TeamDto>> Handle(GetTeamQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<TeamDto>();

            var team = await _teamRepository.GetByIdAsync(request.Id);
            if (team == null)
            {
                return result;
            }

            result.Value = new TeamDto
            {
                Id = team.Id,
                Name = team.Name
            };

            return result;
        }
    }
}
