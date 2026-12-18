using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.DTOs;
using MediatR;
using System;

namespace KooliProjekt.Application.Features.Assignments
{
    public class ListAssignmentsQuery : IRequest<OperationResult<PagedResult<AssignmentDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string AssignmentName { get; set; }
        public int? TeamLeadId { get; set; }

        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }

        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }

        public decimal? EstimatedHoursFrom { get; set; }
        public decimal? EstimatedHoursTo { get; set; }

        public bool? FixedPrice { get; set; }
    }
}
