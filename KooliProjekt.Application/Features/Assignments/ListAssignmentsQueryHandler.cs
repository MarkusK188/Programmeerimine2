using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Assignments
{
    public class ListAssignmentsQueryHandler :
        IRequestHandler<ListAssignmentsQuery, OperationResult<PagedResult<AssignmentDto>>>
    {
        private readonly IAssignmentRepository _assignmentRepository;

        public ListAssignmentsQueryHandler(IAssignmentRepository assignmentRepository)
        {
            _assignmentRepository = assignmentRepository;
        }

        public async Task<OperationResult<PagedResult<AssignmentDto>>> Handle(
            ListAssignmentsQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _assignmentRepository.ListAsync(
                request.Page,
                request.PageSize
            );

            var page = new PagedResult<AssignmentDto>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                PageCount = result.PageCount,
                RowCount = result.RowCount,

                Results = result.Results.Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    AssignmentName = a.AssignmentName,
                    StartDate = a.StartDate,
                    DueDate = a.DueDate,
                    EstimatedHours = a.EstimatedHours,
                    FixedPrice = a.FixedPrice,
                    TeamLeadId = a.TeamLead == null ? (int?)null : a.TeamLead.Id,
                    TeamLeadUserName = a.TeamLead == null ? null : a.TeamLead.UserName,
                    AssignmentDesc = a.AssignmentDesc
                }).ToList()
            };

            return new OperationResult<PagedResult<AssignmentDto>>(page);
        }
    }
}