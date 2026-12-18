
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQueryHandler :
        IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserDto>>>
    {
        private readonly IUserRepository _userRepository;

        public ListUsersQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<PagedResult<UserDto>>> Handle(
            ListUsersQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _userRepository.ListFilteredAsync(
                request.Page,
                request.PageSize,
                request.UserName,
                request.Email,
                null,
                null,
                request.IsTeamLead,
                request.IsAssignedToTeam
            );

            var page = new PagedResult<UserDto>
            {
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                PageCount = result.PageCount,
                RowCount = result.RowCount,
                Results = result.Results.Select(u => new UserDto
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    Role = u.Role
                }).ToList()
            };

            return new OperationResult<PagedResult<UserDto>>(page);
        }
    }
}
