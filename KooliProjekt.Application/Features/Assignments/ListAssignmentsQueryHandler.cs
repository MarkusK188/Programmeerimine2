
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Assignments
{
    public class ListAssignmentsQueryHandler :
        IRequestHandler<ListAssignmentsQuery, OperationResult<PagedResult<AssignmentDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListAssignmentsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<AssignmentDto>>> Handle(
            ListAssignmentsQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssignmentDto>>();

            result.Value = PagedResult<AssignmentDto>.Empty(request.PageSize);

            if (request.TeamLeadId.HasValue && request.TeamLeadId <= 0)
                return result;

            if (request.StartDateFrom.HasValue &&
                request.StartDateTo.HasValue &&
                request.StartDateFrom > request.StartDateTo)
                return result;

            if (request.DueDateFrom.HasValue &&
                request.DueDateTo.HasValue &&
                request.DueDateFrom > request.DueDateTo)
                return result;

            if (request.EstimatedHoursFrom.HasValue &&
                request.EstimatedHoursTo.HasValue &&
                request.EstimatedHoursFrom > request.EstimatedHoursTo)
                return result;

            var query = _dbContext.Assignments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.AssignmentName))
            {
                var name = request.AssignmentName.Trim();
                query = query.Where(a => a.AssignmentName.Contains(name));
            }

            if (request.TeamLeadId.HasValue)
                query = query.Where(a => a.TeamLead.Id == request.TeamLeadId.Value);

            if (request.StartDateFrom.HasValue)
                query = query.Where(a => a.StartDate >= request.StartDateFrom.Value);

            if (request.StartDateTo.HasValue)
            {
                var dateTo = request.StartDateTo.Value.AddDays(1);
                query = query.Where(a => a.StartDate < dateTo);
            }

            if (request.DueDateFrom.HasValue)
                query = query.Where(a => a.DueDate >= request.DueDateFrom.Value);

            if (request.DueDateTo.HasValue)
            {
                var dateTo = request.DueDateTo.Value.AddDays(1);
                query = query.Where(a => a.DueDate < dateTo);
            }

            if (request.EstimatedHoursFrom.HasValue)
                query = query.Where(a => a.EstimatedHours >= request.EstimatedHoursFrom.Value);

            if (request.EstimatedHoursTo.HasValue)
                query = query.Where(a => a.EstimatedHours <= request.EstimatedHoursTo.Value);

            if (request.FixedPrice.HasValue)
                query = query.Where(a => a.FixedPrice == request.FixedPrice.Value);

            result.Value = await query
                .OrderByDescending(a => a.Id)
                .AsNoTracking()
                .Select(a => new AssignmentDto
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
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}
