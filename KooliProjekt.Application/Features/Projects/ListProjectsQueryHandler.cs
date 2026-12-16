using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class ListProjectsQueryHandler :
        IRequestHandler<ListProjectsQuery, OperationResult<PagedResult<ProjectDto>>>
    {
        private readonly IProjectRepository _projectRepository;

        public ListProjectsQueryHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<OperationResult<PagedResult<ProjectDto>>> Handle(
            ListProjectsQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _projectRepository.ListAsync(
                request.Page,
                request.PageSize
            );

            var page = new PagedResult<ProjectDto>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                PageCount = result.PageCount,
                RowCount = result.RowCount,
                Results = result.Results.Select(p => new ProjectDto
                {
                    Id = p.Id,
                    ProjectName = p.ProjectName,
                    StartDate = p.StartDate,
                    DueDate = p.DueDate,
                    Budget = p.Budget,
                    HourlyRate = p.HourlyRate,
                    TeamId = p.Team == null ? (int?)null : p.Team.Id
                }).ToList()
            };

            return new OperationResult<PagedResult<ProjectDto>>(page);
        }
    }
}