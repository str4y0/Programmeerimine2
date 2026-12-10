using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Predictions
{
    public class DeletePredictionCommandHandler : IRequestHandler<DeletePredictionCommand, OperationResult>
    {
        private readonly IPredictionRepository _predictionRepository;

        public DeletePredictionCommandHandler(IPredictionRepository predictionRepository)
        {
            _predictionRepository = predictionRepository;
        }

        public async Task<OperationResult> Handle(DeletePredictionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var prediction = await _predictionRepository.GetByIdAsync(request.Id);
            if (prediction == null)
            {
                return result.AddPropertyError("Id", "Cannot find prediction with ID " + request.Id);
            }

            await _predictionRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}
