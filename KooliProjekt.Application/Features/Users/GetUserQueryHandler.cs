using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler :
        IRequestHandler<GetUserQuery, OperationResult<UserDto>>
    {
        private readonly IUserRepository _userRepository;

        public GetUserQueryHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult<UserDto>> Handle(
            GetUserQuery request,
            CancellationToken cancellationToken)
        {
            var item = await _userRepository.GetByIdAsync(request.Id);

            UserDto dto = null;

            if (item != null)
            {
                dto = new UserDto
                {
                    Id = item.Id,
                    UserName = item.UserName,
                    Email = item.Email,
                    Role = item.Role,
                    IsAdmin = item.IsAdmin
                };
            }

            return new OperationResult<UserDto>(dto);
        }
    }
}