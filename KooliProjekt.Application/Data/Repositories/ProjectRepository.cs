using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public class ProjectRepository : BaseRepository<Project>, IProjectRepository
    {
        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
        }

        public override async Task<PagedResult<Project>> ListAsync(int pageNumber, int pageSize)
        {
            return await DbContext.Projects
                .Include(p => p.Team)
                .GetPagedAsync(pageNumber, pageSize);
        }

        public override async Task<Project> GetByIdAsync(int id)
        {
            return await DbContext.Projects
                .Include(p => p.Team)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task ClearTeamReferenceAsync(int teamId)
        {
            var projects = await DbContext.Projects
                .Where(p => p.Team.Id == teamId)
                .ToListAsync();

            foreach (var project in projects)
            {
                project.Team = null;
            }

            await DbContext.SaveChangesAsync();
        }
    }
}