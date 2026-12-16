using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Projects
{
    public class SaveProjectCommandHandler :
        IRequestHandler<SaveProjectCommand, OperationResult>
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ITeamRepository _teamRepository;

        public SaveProjectCommandHandler(
            IProjectRepository projectRepository,
            ITeamRepository teamRepository)
        {
            _projectRepository = projectRepository;
            _teamRepository = teamRepository;
        }

        public async Task<OperationResult> Handle(
            SaveProjectCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            Team team = null;

            if (request.TeamId.HasValue)
            {
                team = await _teamRepository.GetByIdAsync(request.TeamId.Value);

                if (team == null)
                {
                    return result.AddPropertyError(
                        "TeamId",
                        "Cannot find team with ID " + request.TeamId);
                }
            }

            Project project;

            if (request.Id == 0)
            {
                project = new Project();
            }
            else
            {
                project = await _projectRepository.GetByIdAsync(request.Id);

                if (project == null)
                {
                    return result.AddError("Project not found");
                }
            }

            project.ProjectName = request.ProjectName;
            project.StartDate = request.StartDate;
            project.DueDate = request.DueDate;
            project.Budget = request.Budget;
            project.HourlyRate = request.HourlyRate;
            project.Team = team;

            if (request.Id == 0)
            {
                await _projectRepository.AddAsync(project);
            }
            else
            {
                await _projectRepository.UpdateAsync(project);
            }

            return result;
        }
    }
}