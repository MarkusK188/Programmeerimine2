using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Projects
{
    internal class DeleteProjectCommandHandler :
        IRequestHandler<DeleteProjectCommand, OperationResult>
    {
        private readonly IProjectRepository _projectRepository;

        public DeleteProjectCommandHandler(IProjectRepository projectRepository)
        {
            _projectRepository = projectRepository;
        }

        public async Task<OperationResult> Handle(
            DeleteProjectCommand request,
            CancellationToken cancellationToken)
        {
            var project = await _projectRepository.GetByIdAsync(request.Id);

            if (project == null)
            {
                return new OperationResult().AddError("Project not found");
            }

            await _projectRepository.DeleteAsync(request.Id);

            return new OperationResult();
        }
    }
}