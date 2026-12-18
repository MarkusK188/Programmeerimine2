
using System;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class ListProjectsQuery : IRequest<OperationResult<PagedResult<ProjectDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string ProjectName { get; set; }
        public int? TeamId { get; set; }

        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }

        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }

        public decimal? BudgetFrom { get; set; }
        public decimal? BudgetTo { get; set; }

        public decimal? HourlyRateFrom { get; set; }
        public decimal? HourlyRateTo { get; set; }

        public bool? IsTeamEmpty { get; set; }
    }
}
