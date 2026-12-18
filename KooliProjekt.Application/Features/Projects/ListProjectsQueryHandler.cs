
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Projects
{
    public class ListProjectsQueryHandler :
        IRequestHandler<ListProjectsQuery, OperationResult<PagedResult<ProjectDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListProjectsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<ProjectDto>>> Handle(
            ListProjectsQuery request,
            CancellationToken cancellationToken)
        {
            if (request.TeamId.HasValue && request.TeamId <= 0 ||
                request.StartDateFrom.HasValue && request.StartDateTo.HasValue &&
                request.StartDateFrom > request.StartDateTo ||
                request.DueDateFrom.HasValue && request.DueDateTo.HasValue &&
                request.DueDateFrom > request.DueDateTo ||
                request.BudgetFrom.HasValue && request.BudgetTo.HasValue &&
                request.BudgetFrom > request.BudgetTo ||
                request.HourlyRateFrom.HasValue && request.HourlyRateTo.HasValue &&
                request.HourlyRateFrom > request.HourlyRateTo)
            {
                return new OperationResult<PagedResult<ProjectDto>>(
                    PagedResult<ProjectDto>.Empty(request.PageSize));
            }

            var query = _dbContext.Projects.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.ProjectName))
            {
                var name = request.ProjectName.Trim();
                query = query.Where(p => p.ProjectName.Contains(name));
            }

            if (request.TeamId.HasValue)
                query = query.Where(p => p.Team != null && p.Team.Id == request.TeamId.Value);

            if (request.StartDateFrom.HasValue)
                query = query.Where(p => p.StartDate >= request.StartDateFrom.Value);

            if (request.StartDateTo.HasValue)
            {
                var dateTo = request.StartDateTo.Value.AddDays(1);
                query = query.Where(p => p.StartDate < dateTo);
            }

            if (request.DueDateFrom.HasValue)
                query = query.Where(p => p.DueDate >= request.DueDateFrom.Value);

            if (request.DueDateTo.HasValue)
            {
                var dateTo = request.DueDateTo.Value.AddDays(1);
                query = query.Where(p => p.DueDate < dateTo);
            }

            if (request.BudgetFrom.HasValue)
                query = query.Where(p => p.Budget >= request.BudgetFrom.Value);

            if (request.BudgetTo.HasValue)
                query = query.Where(p => p.Budget <= request.BudgetTo.Value);

            if (request.HourlyRateFrom.HasValue)
                query = query.Where(p => p.HourlyRate >= request.HourlyRateFrom.Value);

            if (request.HourlyRateTo.HasValue)
                query = query.Where(p => p.HourlyRate <= request.HourlyRateTo.Value);

            if (request.IsTeamEmpty == true)
                query = query.Where(p => p.Team == null);

            if (request.IsTeamEmpty == false)
                query = query.Where(p => p.Team != null);

            var page = await query
                .OrderByDescending(p => p.Id)
                .AsNoTracking()
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    ProjectName = p.ProjectName,
                    StartDate = p.StartDate,
                    DueDate = p.DueDate,
                    Budget = p.Budget,
                    HourlyRate = p.HourlyRate,
                    TeamId = p.Team == null ? (int?)null : p.Team.Id
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return new OperationResult<PagedResult<ProjectDto>>(page);
        }
    }
}
