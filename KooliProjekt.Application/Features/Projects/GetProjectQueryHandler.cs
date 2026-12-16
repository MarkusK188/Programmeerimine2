using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Projects
{
    public class GetProjectQueryHandler :
        IRequestHandler<GetProjectQuery, OperationResult<ProjectDto>>
    {
        private readonly IProjectRepository _projectRepository;

        public GetProjectQueryHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<OperationResult<ProjectDto>> Handle(
            GetProjectQuery request,
            CancellationToken cancellationToken)
        {
            var item = await _projectRepository.GetByIdAsync(request.Id);

            ProjectDto dto = null;

            if (item != null)
            {
                dto = new ProjectDto
                {
                    Id = item.Id,
                    ProjectName = item.ProjectName,
                    StartDate = item.StartDate,
                    DueDate = item.DueDate,
                    Budget = item.Budget,
                    HourlyRate = item.HourlyRate,
                    TeamId = item.Team == null ? (int?)null : item.Team.Id
                };
            }

            return new OperationResult<ProjectDto>(dto);
        }
    }
}