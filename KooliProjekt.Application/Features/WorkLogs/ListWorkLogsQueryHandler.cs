
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class ListWorkLogsQueryHandler : IRequestHandler<ListWorkLogsQuery, OperationResult<PagedResult<WorkLogDto>>>
    {
        private readonly IWorkLogRepository _workLogRepository;

        public ListWorkLogsQueryHandler(IWorkLogRepository workLogRepository)
        {
            _workLogRepository = workLogRepository;
        }

        public async Task<OperationResult<PagedResult<WorkLogDto>>> Handle(
            ListWorkLogsQuery request,
            CancellationToken cancellationToken)
        {
            if ((request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom > request.DateTo)
                || (request.TimeSpentFrom.HasValue && request.TimeSpentTo.HasValue && request.TimeSpentFrom > request.TimeSpentTo)
                || (request.AssignmentId.HasValue && request.AssignmentId <= 0)
                || (request.ImplementerId.HasValue && request.ImplementerId <= 0)
                || request.Page < 1
                || request.PageSize < 1)
            {
                return new OperationResult<PagedResult<WorkLogDto>>(
                    PagedResult<WorkLogDto>.Empty(request.PageSize));
            }

            var page = await _workLogRepository.ListFilteredAsync(
                request.Page,
                request.PageSize,
                request.AssignmentId,
                request.ImplementerId,
                request.DateFrom,
                request.DateTo,
                request.TimeSpentFrom,
                request.TimeSpentTo,
                request.Description);

            var results = page.Results.Select(w => new WorkLogDto
            {
                Id = w.Id,
                AssignmentId = w.Assignment == null ? (int?)null : w.Assignment.Id,
                AssignmentName = w.Assignment == null ? null : w.Assignment.AssignmentName,
                Date = w.Date,
                TimeSpent = w.TimeSpent,
                ImplementerId = w.Implementer == null ? (int?)null : w.Implementer.Id,
                ImplementerUserName = w.Implementer == null ? null : w.Implementer.UserName,
                Description = w.Description
            }).ToList();

            var result = new PagedResult<WorkLogDto>
            {
                CurrentPage = page.CurrentPage,
                PageSize = page.PageSize,
                PageCount = page.PageCount,
                RowCount = page.RowCount,
                Results = results
            };

            return new OperationResult<PagedResult<WorkLogDto>>(result);
        }
    }
}
