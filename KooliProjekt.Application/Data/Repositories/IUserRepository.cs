using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUserRepository : IBaseRepositoy<User>
    {
        Task<bool> IsUserNameTakenAsync(string userName, int excludeUserId);
        Task<bool> IsReferencedAsync(int userId);
    }
}