
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class GetWorkLogQueryHandler : IRequestHandler<GetWorkLogQuery, OperationResult<WorkLogDto>>
    {
        private readonly IWorkLogRepository _workLogRepository;

        public GetWorkLogQueryHandler(IWorkLogRepository workLogRepository)
        {
            _workLogRepository = workLogRepository;
        }

        public async Task<OperationResult<WorkLogDto>> Handle(
            GetWorkLogQuery request,
            CancellationToken cancellationToken)
        {
            var item = await _workLogRepository.GetByIdAsync(request.Id);

            if (item == null)
            {
                return new OperationResult<WorkLogDto>(null);
            }

            var dto = new WorkLogDto
            {
                Id = item.Id,
                AssignmentId = item.Assignment == null ? (int?)null : item.Assignment.Id,
                AssignmentName = item.Assignment == null ? null : item.Assignment.AssignmentName,
                Date = item.Date,
                TimeSpent = item.TimeSpent,
                ImplementerId = item.Implementer == null ? (int?)null : item.Implementer.Id,
                ImplementerUserName = item.Implementer == null ? null : item.Implementer.UserName,
                Description = item.Description
            };

            return new OperationResult<WorkLogDto>(dto);
        }
    }
}
