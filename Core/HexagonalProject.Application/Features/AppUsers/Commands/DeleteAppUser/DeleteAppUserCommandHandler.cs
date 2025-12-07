using HexagonalProject.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalProject.Application.Features.AppUsers.Commands.DeleteAppUser
{
    public class DeleteAppUserCommandHandler : IRequestHandler<DeleteAppUserCommand, DeleteAppUserCommandResponse>
    {
        private readonly IAppUserRepository _repository;

        public DeleteAppUserCommandHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<DeleteAppUserCommandResponse> Handle(DeleteAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = await _repository.GetByIdAsync(request.Id);
            
            if (appUser == null)
            {
                return new DeleteAppUserCommandResponse
                {
                    Success = false,
                    Message = "AppUser bulunamadı"
                };
            }

            await _repository.DeleteAsync(request.Id);

            return new DeleteAppUserCommandResponse
            {
                Success = true,
                Message = "AppUser başarıyla silindi"
            };
        }
    }
}
