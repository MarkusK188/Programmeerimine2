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
    public class AddMyWorkLogCommandHandler :
        IRequestHandler<AddMyWorkLogCommand, OperationResult<int?>>,
        ITransactional
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public AddMyWorkLogCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(
            AddMyWorkLogCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<int?>();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var assignment = await _dbContext.Assignments
            .Include(a => a.TeamLead)
            .FirstOrDefaultAsync(a => a.Id == request.AssignmentId, cancellationToken);

            if (assignment == null)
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
                result.AddError("You cannot add work logs to this assignment");
                return result;
            }

            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Id == userId.Value, cancellationToken);

            if (user == null)
            {
                result.AddError("User not found");
                return result;
            }

            var workLog = new WorkLog
            {
                Assignment = assignment,
                Implementer = user,
                Date = request.Date,
                TimeSpent = request.TimeSpent,
                Description = request.Description
            };

            _dbContext.WorkLogs.Add(workLog);

            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = workLog.Id;

            return result;
        }
    }
}