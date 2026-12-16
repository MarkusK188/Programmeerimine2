using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using MediatR;
using OperationResult = KooliProjekt.Application.Infrastructure.Results.OperationResult;

namespace KooliProjekt.Application.Features.Users
{
    public class DeleteUserCommandHandler :
        IRequestHandler<DeleteUserCommand, OperationResult>
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<OperationResult> Handle(
            DeleteUserCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var user = await _userRepository.GetByIdAsync(request.Id);

            if (user == null)
                return result.AddError("User not found");

            var isReferenced = await _userRepository.IsReferencedAsync(request.Id);

            if (isReferenced)
            {
                return result.AddError(
                    "User is referenced by other records and cannot be deleted");
            }

            await _userRepository.DeleteAsync(request.Id);

            return result;
        }
    }
}