using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListFilesQuery : IRequest<OperationResult<IList<string>>>
    {
        public int TeamId { get; set; }

        // Otsing failinime seest
        public string Name { get; set; }

        // Fikseeritud väärtus: faililaiend, nt "png" või ".png"
        public string Extension { get; set; }
    }
}
