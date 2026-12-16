using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Assignments
{
    public class DeleteAssignmentCommandHandler :
        IRequestHandler<DeleteAssignmentCommand, OperationResult>
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IWorkLogRepository _workLogRepository;
        private readonly IAttachementRepository _attachementRepository;

        public DeleteAssignmentCommandHandler(
            IAssignmentRepository assignmentRepository,
            IWorkLogRepository workLogRepository,
            IAttachementRepository attachementRepository)
        {
            _assignmentRepository = assignmentRepository;
            _workLogRepository = workLogRepository;
            _attachementRepository = attachementRepository;
        }

        public async Task<OperationResult> Handle(
            DeleteAssignmentCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var assignment = await _assignmentRepository.GetByIdAsync(request.Id);

            if (assignment == null)
                return result.AddError("Assignment not found");

            // Kustutame esmalt seotud kirjed.
            // Selleks vajame vastavate repository’de Delete meetodeid.
            await _workLogRepository.DeleteByAssignmentIdAsync(request.Id);
            await _attachementRepository.DeleteByAssignmentIdAsync(request.Id);
            await _assignmentRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}