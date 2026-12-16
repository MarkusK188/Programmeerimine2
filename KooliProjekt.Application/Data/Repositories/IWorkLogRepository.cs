using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IWorkLogRepository : IBaseRepositoy<WorkLog>
    {
        Task DeleteByAssignmentIdAsync(int assignmentId);
    }
}