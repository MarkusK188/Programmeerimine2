
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface ITeamRepository : IBaseRepositoy<Team>
    {
        Task<PagedResult<Team>> ListFilteredAsync(
            int pageNumber,
            int pageSize,
            int? teamLeadId,
            bool? isTeamLeadEmpty);
    }
}
