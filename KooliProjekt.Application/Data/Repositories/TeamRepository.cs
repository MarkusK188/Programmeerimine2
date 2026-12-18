using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TeamRepository : BaseRepository<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Team>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Teams
                .Include(t => t.TeamLead)
                .Include(t => t.User)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public async Task<PagedResult<Team>> ListFilteredAsync(
            int pageNumber,
            int pageSize,
            int? teamLeadId,
            bool? isTeamLeadEmpty)
        {
            var query = DbContext.Teams
                .Include(t => t.TeamLead)
                .Include(t => t.User)
                .AsQueryable();

            if (teamLeadId.HasValue)
            {
                query = query.Where(t => t.TeamLead != null && t.TeamLead.Id == teamLeadId.Value);
            }

            if (isTeamLeadEmpty.HasValue)
            {
                query = query.Where(t => (t.TeamLead == null) == isTeamLeadEmpty.Value);
            }

            return await query.GetPagedAsync(pageNumber, pageSize);
        }

        public override async Task<Team> GetByIdAsync(int id)
        {
            return await DbContext.Teams
                .Include(t => t.TeamLead)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}