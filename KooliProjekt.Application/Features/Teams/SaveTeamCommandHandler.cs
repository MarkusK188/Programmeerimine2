using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Teams
{
    public class SaveTeamCommandHandler :
        IRequestHandler<SaveTeamCommand, OperationResult>
    {
        private readonly ITeamRepository _teamRepository;
        private readonly IUserRepository _userRepository;

        public SaveTeamCommandHandler(
            ITeamRepository teamRepository,
            IUserRepository userRepository)
        {
            _teamRepository = teamRepository;
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(
            SaveTeamCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var teamLead = await _userRepository.GetByIdAsync(request.TeamLeadId);

            if (teamLead == null)
                return result.AddPropertyError(
                    "TeamLeadId",
                    "Cannot find user with ID " + request.TeamLeadId);

            User user = null;

            if (request.UserId.HasValue)
            {
                user = await _userRepository.GetByIdAsync(request.UserId.Value);

                if (user == null)
                    return result.AddPropertyError(
                        "UserId",
                        "Cannot find user with ID " + request.UserId.Value);
            }

            Team team;

            if (request.Id == 0)
            {
                team = new Team();
            }
            else
            {
                team = await _teamRepository.GetByIdAsync(request.Id);

                if (team == null)
                    return result.AddError("Team not found");
            }

            team.TeamLead = teamLead;
            team.User = user;

            if (request.Id == 0)
                await _teamRepository.AddAsync(team);
            else
                await _teamRepository.UpdateAsync(team);

            return result;
        }
    }
}