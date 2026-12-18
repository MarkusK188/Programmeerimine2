
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUserRepository : IBaseRepositoy<User>
    {
        Task<bool> IsUserNameTakenAsync(string userName, int excludeUserId);
        Task<bool> IsReferencedAsync(int userId);

        Task<PagedResult<User>> ListFilteredAsync(
            int pageNumber,
            int pageSize,
            string userName,
            string email,
            string role,
            bool? isAdmin,
            bool? isTeamLead,
            bool? isAssignedToTeam);
    }
}
