using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyWorkLogsQueryHandler :
        IRequestHandler<MyWorkLogsQuery, OperationResult<PagedResult<WorkLogDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyWorkLogsQueryHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<WorkLogDto>>> Handle(
            MyWorkLogsQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<WorkLogDto>>();

            var userId = _userProvider.UserId();

            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var query = _dbContext.WorkLogs
                .Where(w => w.Implementer.Id == userId.Value)
                .Select(w => new WorkLogDto
                {
                    Id = w.Id,
                    AssignmentId = w.Assignment == null
                        ? (int?)null
                        : w.Assignment.Id,
                    AssignmentName = w.Assignment == null
                        ? null
                        : w.Assignment.AssignmentName,
                    Date = w.Date,
                    TimeSpent = w.TimeSpent,
                    ImplementerId = w.Implementer.Id,
                    ImplementerUserName = w.Implementer.UserName,
                    Description = w.Description
                });

            result.Value = await query.GetPagedAsync(
                request.Page,
                request.PageSize);

            return result;
        }
    }
}