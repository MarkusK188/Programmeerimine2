using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class GetTeamQueryHandler :
        IRequestHandler<GetTeamQuery, OperationResult<TeamDto>>
    {
        private readonly ITeamRepository _teamRepository;

        public GetTeamQueryHandler(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<OperationResult<TeamDto>> Handle(
            GetTeamQuery request,
            CancellationToken cancellationToken)
        {
            var item = await _teamRepository.GetByIdAsync(request.Id);

            TeamDto dto = null;

            if (item != null)
            {
                dto = new TeamDto
                {
                    Id = item.Id,
                    TeamLeadId = item.TeamLead == null ? (int?)null : item.TeamLead.Id,
                    TeamLeadUserName = item.TeamLead == null ? null : item.TeamLead.UserName,
                    UserId = item.User == null ? (int?)null : item.User.Id,
                    UserName = item.User == null ? null : item.User.UserName
                };
            }

            return new OperationResult<TeamDto>(dto);
        }
    }
} 