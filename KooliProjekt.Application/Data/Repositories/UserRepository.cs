
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<bool> IsUserNameTakenAsync(string userName, int excludeUserId)
        {
            return await DbContext.Users.AnyAsync(
                u => u.UserName == userName && u.Id != excludeUserId);
        }

        public async Task<bool> IsReferencedAsync(int userId)
        {
            return await DbContext.Teams.AnyAsync(t =>
                       t.TeamLead.Id == userId ||
                       (t.User != null && t.User.Id == userId))
                   || await DbContext.Assignments.AnyAsync(a =>
                       a.TeamLead.Id == userId)
                   || await DbContext.WorkLogs.AnyAsync(w =>
                       w.Implementer.Id == userId)
                   || await DbContext.Attachements.AnyAsync(a =>
                       a.UploadedBy.Id == userId);
        }

        public async Task<PagedResult<User>> ListFilteredAsync(
            int pageNumber,
            int pageSize,
            string userName,
            string email,
            string role,
            bool? isAdmin,
            bool? isTeamLead,
            bool? isAssignedToTeam)
        {
            var query = DbContext.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(u => u.UserName.Contains(userName));

            if (!string.IsNullOrWhiteSpace(email))
                query = query.Where(u => u.Email.Contains(email));

            if (!string.IsNullOrWhiteSpace(role))
                query = query.Where(u => u.Role == role);

            if (isAdmin.HasValue)
                query = query.Where(u => u.IsAdmin == isAdmin.Value);

            if (isTeamLead.HasValue)
                query = query.Where(u =>
                    DbContext.Teams.Any(t => t.TeamLead.Id == u.Id) == isTeamLead.Value);

            if (isAssignedToTeam.HasValue)
                query = query.Where(u =>
                    DbContext.Teams.Any(t => t.User != null && t.User.Id == u.Id) == isAssignedToTeam.Value);

            return await query.GetPagedAsync(pageNumber, pageSize);
        }
    }
}
