
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class WorkLogRepository : BaseRepository<WorkLog>, IWorkLogRepository
    {
        public WorkLogRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<WorkLog>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.WorkLogs
                .Include(w => w.Assignment)
                .Include(w => w.Implementer)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<PagedResult<WorkLog>> ListFilteredAsync(
            int pageNumber,
            int pageSize,
            int? assignmentId,
            int? implementerId,
            System.DateTime? dateFrom,
            System.DateTime? dateTo,
            decimal? timeSpentFrom,
            decimal? timeSpentTo,
            string description)
        {
            var query = DbContext.WorkLogs
                .Include(w => w.Assignment)
                .Include(w => w.Implementer)
                .AsQueryable();

            if (assignmentId.HasValue)
                query = query.Where(w => w.Assignment != null && w.Assignment.Id == assignmentId.Value);

            if (implementerId.HasValue)
                query = query.Where(w => w.Implementer != null && w.Implementer.Id == implementerId.Value);

            if (dateFrom.HasValue)
                query = query.Where(w => w.Date >= dateFrom.Value);

            if (dateTo.HasValue)
                query = query.Where(w => w.Date <= dateTo.Value);

            if (timeSpentFrom.HasValue)
                query = query.Where(w => w.TimeSpent >= timeSpentFrom.Value);

            if (timeSpentTo.HasValue)
                query = query.Where(w => w.TimeSpent <= timeSpentTo.Value);

            if (!string.IsNullOrWhiteSpace(description))
                query = query.Where(w => w.Description.Contains(description));

            return await query.GetPagedAsync(pageNumber, pageSize);
        }

        public override async Task<WorkLog> GetByIdAsync(int id)
        {
            return await DbContext.WorkLogs
                .Include(w => w.Assignment)
                .Include(w => w.Implementer)
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task DeleteByAssignmentIdAsync(int assignmentId)
        {
            var items = await DbContext.WorkLogs
                .Where(w => w.Assignment.Id == assignmentId)
                .ToListAsync();

            DbContext.WorkLogs.RemoveRange(items);
            await DbContext.SaveChangesAsync();
        }
    }
}
