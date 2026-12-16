using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Teams
{
    public class DeleteTeamCommandHandler :
        IRequestHandler<DeleteTeamCommand, OperationResult>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IProjectRepository _projectRepository;

        public DeleteTeamCommandHandler(
            ITeamRepository teamRepository,
            IProjectRepository projectRepository)
        {
            _teamRepository = teamRepository;
            _projectRepository = projectRepository;
        }

        public async Task<OperationResult> Handle(
            DeleteTeamCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var team = await _teamRepository.GetByIdAsync(request.Id);

            if (team == null)
                return result.AddError("Team not found");

            await _projectRepository.ClearTeamReferenceAsync(request.Id);
            await _teamRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}