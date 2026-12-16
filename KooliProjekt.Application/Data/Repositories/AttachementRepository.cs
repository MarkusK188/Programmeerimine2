using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Data.Repositories
{
    public class AttachementRepository : BaseRepository<Attachement>, IAttachementRepository
    {
        public AttachementRepository(ApplicationDbContext context) : base(context)
        {
        }
        public async Task DeleteByAssignmentIdAsync(int assignmentId)
        {
            var items = await DbContext.Attachements
                .Where(a => a.Assignment.Id == assignmentId)
                .ToListAsync();

            DbContext.Attachements.RemoveRange(items);
            await DbContext.SaveChangesAsync();
        }
    }
}