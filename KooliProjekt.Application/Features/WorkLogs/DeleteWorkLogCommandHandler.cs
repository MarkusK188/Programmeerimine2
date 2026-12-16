
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class DeleteWorkLogCommandHandler : IRequestHandler<DeleteWorkLogCommand, OperationResult>
    {
        private readonly IWorkLogRepository _workLogRepository;

        public DeleteWorkLogCommandHandler(IWorkLogRepository workLogRepository)
        {
            _workLogRepository = workLogRepository;
        }

        public async Task<OperationResult> Handle(
            DeleteWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var workLog = await _workLogRepository.GetByIdAsync(request.Id);

            if (workLog == null)
            {
                return result.AddError("WorkLog not found");
            }

            await _workLogRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}
