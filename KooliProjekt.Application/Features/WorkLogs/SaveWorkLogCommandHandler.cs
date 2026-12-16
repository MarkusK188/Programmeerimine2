
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class SaveWorkLogCommandHandler : IRequestHandler<SaveWorkLogCommand, OperationResult>
    {
        private readonly IWorkLogRepository _workLogRepository;
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IUserRepository _userRepository;

        public SaveWorkLogCommandHandler(
            IWorkLogRepository workLogRepository,
            IAssignmentRepository assignmentRepository,
            IUserRepository userRepository)
        {
            _workLogRepository = workLogRepository;
            _assignmentRepository = assignmentRepository;
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(
            SaveWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var assignment = await _assignmentRepository.GetByIdAsync(request.AssignmentId);
            if (assignment == null)
            {
                return result.AddPropertyError(
                    "AssignmentId",
                    "Cannot find assignment with ID " + request.AssignmentId);
            }

            var implementer = await _userRepository.GetByIdAsync(request.ImplementerId);
            if (implementer == null)
            {
                return result.AddPropertyError(
                    "ImplementerId",
                    "Cannot find user with ID " + request.ImplementerId);
            }

            WorkLog workLog;

            if (request.Id == 0)
            {
                workLog = new WorkLog();
            }
            else
            {
                workLog = await _workLogRepository.GetByIdAsync(request.Id);

                if (workLog == null)
                {
                    return result.AddError("WorkLog not found");
                }
            }

            workLog.Assignment = assignment;
            workLog.Date = request.Date;
            workLog.TimeSpent = request.TimeSpent;
            workLog.Implementer = implementer;
            workLog.Description = request.Description;

            if (request.Id == 0)
            {
                await _workLogRepository.AddAsync(workLog);
            }
            else
            {
                await _workLogRepository.UpdateAsync(workLog);
            }

            return result;
        }
    }
}
