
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
