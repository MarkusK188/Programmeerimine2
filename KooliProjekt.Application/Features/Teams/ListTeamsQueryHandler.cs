using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQueryHandler :
        IRequestHandler<ListTeamsQuery, OperationResult<PagedResult<TeamDto>>>
    {
        private readonly ITeamRepository _teamRepository;

        public ListTeamsQueryHandler(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<OperationResult<PagedResult<TeamDto>>> Handle(
            ListTeamsQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _teamRepository.ListAsync(
                request.Page,
                request.PageSize
            );

            var page = new PagedResult<TeamDto>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                PageCount = result.PageCount,
                RowCount = result.RowCount,
                Results = result.Results.Select(t => new TeamDto
                {
                    Id = t.Id,
                    TeamLeadId = t.TeamLead == null ? (int?)null : t.TeamLead.Id,
                    TeamLeadUserName = t.TeamLead == null ? null : t.TeamLead.UserName,
                    UserId = t.User == null ? (int?)null : t.User.Id,
                    UserName = t.User == null ? null : t.User.UserName
                }).ToList()
            };

            return new OperationResult<PagedResult<TeamDto>>(page);
        }
    }
}