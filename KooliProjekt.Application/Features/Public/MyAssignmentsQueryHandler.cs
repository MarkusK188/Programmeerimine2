using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyAssignmentsQueryHandler :
        IRequestHandler<MyAssignmentsQuery, OperationResult<PagedResult<AssignmentDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyAssignmentsQueryHandler(
            ApplicationDbContext dbContext,
            IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<AssignmentDto>>> Handle(
            MyAssignmentsQuery request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssignmentDto>>();
            var userId = _userProvider.UserId();

            if (userId == null)
            {
                result.AddError("User not found");
                return result;
            }

            var teamLeadIds = _dbContext.Teams
                .Where(t => t.User != null && t.User.Id == userId.Value)
                .Select(t => t.TeamLead.Id);

            var query = _dbContext.Assignments
                .Where(a => a.TeamLead != null && teamLeadIds.Contains(a.TeamLead.Id))
                .Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    AssignmentName = a.AssignmentName,
                    StartDate = a.StartDate,
                    DueDate = a.DueDate,
                    EstimatedHours = a.EstimatedHours,
                    FixedPrice = a.FixedPrice,
                    TeamLeadId = a.TeamLead.Id,
                    TeamLeadUserName = a.TeamLead.UserName,
                    AssignmentDesc = a.AssignmentDesc
                });

            result.Value = await query.GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}