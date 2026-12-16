using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IProjectRepository : IBaseRepositoy<Project>
    {
        Task ClearTeamReferenceAsync(int teamId);
    }
}