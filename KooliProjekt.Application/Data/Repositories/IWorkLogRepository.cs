
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IWorkLogRepository : IBaseRepositoy<WorkLog>
    {
        Task DeleteByAssignmentIdAsync(int assignmentId);

        Task<PagedResult<WorkLog>> ListFilteredAsync(
            int pageNumber,
            int pageSize,
            int? assignmentId,
            int? implementerId,
            System.DateTime? dateFrom,
            System.DateTime? dateTo,
            decimal? timeSpentFrom,
            decimal? timeSpentTo,
            string description);
    }
}
