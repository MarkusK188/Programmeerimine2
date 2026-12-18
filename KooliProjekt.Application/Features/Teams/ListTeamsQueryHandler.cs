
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
            if (request.TeamLeadId.HasValue && request.TeamLeadId.Value <= 0)
            {
                return new OperationResult<PagedResult<TeamDto>>(
                    PagedResult<TeamDto>.Empty(request.PageSize));
            }

            var result = await _teamRepository.ListFilteredAsync(
                request.Page,
                request.PageSize,
                request.TeamLeadId,
                request.IsTeamLeadEmpty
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
