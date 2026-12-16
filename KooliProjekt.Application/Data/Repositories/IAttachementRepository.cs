using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories
{
    public interface IAttachementRepository : IBaseRepositoy<Attachement>
    {
        Task DeleteByAssignmentIdAsync(int assignmentId);
    }
}