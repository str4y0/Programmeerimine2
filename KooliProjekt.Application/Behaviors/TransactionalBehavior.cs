using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Behaviors
{
    public class TransactionalBehavior<TRequest, TResponse> :
        IPipelineBehavior<TRequest, TResponse>
        where TRequest : ITransactional
        where TResponse : OperationResult, new()
    {
        private readonly IUnitOfWork _unitOfWork;

        public TransactionalBehavior(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            TResponse response = default;

            try
            {
                Debug.WriteLine("Begin transaction");
                _unitOfWork.BeginTransaction();

                response = await next();

                Debug.WriteLine("Commit transaction");
                _unitOfWork.Commit();
            }
            catch
            {
                Debug.WriteLine("Rollback transaction");
                _unitOfWork.Rollback();

                throw;
            }

            return response;
        }
    }
}
