
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.Features.Teams
{
    public class ListTeamsQuery : IRequest<OperationResult<PagedResult<TeamDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string TeamName { get; set; }
        public int? TeamLeadId { get; set; }
        public int? MembersCountFrom { get; set; }
        public int? MembersCountTo { get; set; }
        public bool? IsTeamLeadEmpty { get; set; }
    }
}
