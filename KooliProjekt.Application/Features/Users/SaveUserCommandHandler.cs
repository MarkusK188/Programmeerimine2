using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler :
        IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;

        public SaveUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(
            SaveUserCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var duplicate = await _userRepository.IsUserNameTakenAsync(
                request.UserName,
                request.Id);

            if (duplicate)
            {
                return result.AddPropertyError(
                    "UserName",
                    "This username is already in use");
            }

            User user;

            if (request.Id == 0)
            {
                user = new User();
            }
            else
            {
                user = await _userRepository.GetByIdAsync(request.Id);

                if (user == null)
                    return result.AddError("User not found");
            }

            user.UserName = request.UserName;
            user.Email = request.Email;
            user.Role = request.Role;
            user.IsAdmin = request.IsAdmin;

            if (!string.IsNullOrWhiteSpace(request.PasswordHash))
                user.PasswordHash = request.PasswordHash;

            if (request.Id == 0)
                await _userRepository.AddAsync(user);
            else
                await _userRepository.UpdateAsync(user);

            return result;
        }
    }
}