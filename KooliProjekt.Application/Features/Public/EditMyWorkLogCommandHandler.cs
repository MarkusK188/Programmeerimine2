using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class EditMyWorkLogCommandHandler :
        IRequestHandler<EditMyWorkLogCommand, OperationResult<int?>>,
        ITransactional
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public EditMyWorkLogCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(
            EditMyWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var workLog = await _dbContext.WorkLogs
                .FirstOrDefaultAsync(w =>
                    w.Id == request.Id &&
                    w.Implementer.Id == userId.Value,
                    cancellationToken);

            if (workLog == null)
            {
                result.AddError("Work log not found");
                return result;
            }

            var assignment = await _dbContext.Assignments
                .Include(a => a.TeamLead)
                .FirstOrDefaultAsync(
                    a => a.Id == request.AssignmentId,
                    cancellationToken);

            if (assignment == null || assignment.TeamLead == null)
            {
                result.AddError("Assignment not found");
                return result;
            }

            var hasAccess = await _dbContext.Teams
                .AnyAsync(t => t.User != null
                    && t.User.Id == userId.Value
                    && t.TeamLead.Id == assignment.TeamLead.Id,
                    cancellationToken);

            if (!hasAccess)
            {
                result.AddError("You cannot use this assignment");
                return result;
            }

            workLog.Assignment = assignment;
            workLog.Date = request.Date;
            workLog.TimeSpent = request.TimeSpent;
            workLog.Description = request.Description;

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = workLog.Id;

            return result;
        }
    }
}