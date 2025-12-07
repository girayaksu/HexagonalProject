using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalProject.Application.Features.AppUsers.Commands.CreateAppUser
{
    public class CreateAppUserCommandHandler : IRequestHandler<CreateAppUserCommand, CreateAppUserCommandResponse>
    {
        private readonly IAppUserRepository _repository;

        public CreateAppUserCommandHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<CreateAppUserCommandResponse> Handle(CreateAppUserCommand request, CancellationToken cancellationToken)
        {
            AppUser appUser = new()
            {
                UserName = request.UserName,
                Email = request.Email,
                PasswordHash = request.PasswordHash,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(appUser);

            return new CreateAppUserCommandResponse
            {
                Id = appUser.Id,
                UserName = appUser.UserName,
                Email = appUser.Email,
                Success = true,
                Message = "AppUser başarıyla oluşturuldu"
            };
        }
    }
}
