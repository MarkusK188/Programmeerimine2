using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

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
    }
}