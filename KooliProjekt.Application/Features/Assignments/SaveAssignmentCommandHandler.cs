using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Assignments
{
    public class SaveAssignmentCommandHandler :
        IRequestHandler<SaveAssignmentCommand, OperationResult>
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly IUserRepository _userRepository;

        public SaveAssignmentCommandHandler(
            IAssignmentRepository assignmentRepository,
            IUserRepository userRepository)
        {
            _assignmentRepository = assignmentRepository;
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(
            SaveAssignmentCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var teamLead = await _userRepository.GetByIdAsync(request.TeamLeadId);

            if (teamLead == null)
                return result.AddPropertyError(
                    "TeamLeadId",
                    "Cannot find user with ID " + request.TeamLeadId
                );

            Assignment assignment;

            if (request.Id == 0)
            {
                assignment = new Assignment();
            }
            else
            {
                assignment = await _assignmentRepository.GetByIdAsync(request.Id);

                if (assignment == null)
                    return result.AddError("Assignment not found");
            }

            assignment.AssignmentName = request.AssignmentName;
            assignment.StartDate = request.StartDate;
            assignment.DueDate = request.DueDate;
            assignment.EstimatedHours = request.EstimatedHours;
            assignment.FixedPrice = request.FixedPrice;
            assignment.TeamLead = teamLead;
            assignment.AssignmentDesc = request.AssignmentDesc;

            if (request.Id == 0)
            {
                await _assignmentRepository.AddAsync(assignment);
            }
            else
            {
                await _assignmentRepository.UpdateAsync(assignment);
            }

            return result;
        }
    }
}