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
    public class DeleteMyWorkLogCommandHandler :
        IRequestHandler<DeleteMyWorkLogCommand, OperationResult<int?>>,
        ITransactional
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public DeleteMyWorkLogCommandHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int?>> Handle(
            DeleteMyWorkLogCommand request,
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

            _dbContext.WorkLogs.Remove(workLog);
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = workLog.Id;

            return result;
        }
    }
}