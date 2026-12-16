using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class AssignmentRepository : BaseRepository<Assignment>, IAssignmentRepository
    {
        public AssignmentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Assignment>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Assignments
                .Include(a => a.TeamLead)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public override async Task<Assignment> GetByIdAsync(int id)
        {
            return await DbContext.Assignments
                .Include(a => a.TeamLead)
                .FirstOrDefaultAsync(a => a.Id == id);
        }
    }
}