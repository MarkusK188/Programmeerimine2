using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Assignments
{
    public class GetAssignmentQueryHandler :
        IRequestHandler<GetAssignmentQuery, OperationResult<AssignmentDto>>
    {
        private readonly IAssignmentRepository _assignmentRepository;

        public GetAssignmentQueryHandler(IAssignmentRepository assignmentRepository)
        {
            _assignmentRepository = assignmentRepository;
        }

        public async Task<OperationResult<AssignmentDto>> Handle(
            GetAssignmentQuery request,
            CancellationToken cancellationToken)
        {
            var item = await _assignmentRepository.GetByIdAsync(request.Id);

            AssignmentDto dto = null;

            if (item != null)
            {
                dto = new AssignmentDto
                {
                    Id = item.Id,
                    AssignmentName = item.AssignmentName,
                    StartDate = item.StartDate,
                    DueDate = item.DueDate,
                    EstimatedHours = item.EstimatedHours,
                    FixedPrice = item.FixedPrice,
                    TeamLeadId = item.TeamLead == null ? (int?)null : item.TeamLead.Id,
                    TeamLeadUserName = item.TeamLead == null ? null : item.TeamLead.UserName,
                    AssignmentDesc = item.AssignmentDesc
                };
            }

            return new OperationResult<AssignmentDto>(dto);
        }
    }
}