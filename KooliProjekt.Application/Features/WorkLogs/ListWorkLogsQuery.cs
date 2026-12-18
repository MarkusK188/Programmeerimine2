
using System;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.Features.WorkLogs
{
    public class ListWorkLogsQuery : IRequest<OperationResult<PagedResult<WorkLogDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? AssignmentId { get; set; }
        public int? ImplementerId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? TimeSpentFrom { get; set; }
        public decimal? TimeSpentTo { get; set; }
        public string Description { get; set; }
    }
}
