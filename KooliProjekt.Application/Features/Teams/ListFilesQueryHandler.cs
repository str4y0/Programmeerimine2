using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<IList<string>>>
    {
        private readonly IFileClient _fileClient;

        public ListFilesQueryHandler(IFileClient fileClient)
        {
            _fileClient = fileClient;
        }

        public async Task<OperationResult<IList<string>>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<IList<string>>();
            result.Value = new List<string>();

            var files = await _fileClient.List(FileStore.ForTeam(request.TeamId));
            IEnumerable<string> filtered = files;

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                filtered = filtered.Where(file => file.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(request.Extension))
            {
                // "png" ja ".png" on samaväärsed
                var extension = request.Extension.Trim();
                if (!extension.StartsWith("."))
                {
                    extension = "." + extension;
                }

                filtered = filtered.Where(file => string.Equals(Path.GetExtension(file), extension, StringComparison.OrdinalIgnoreCase));
            }

            result.Value = filtered.ToList();

            return result;
        }
    }
}
