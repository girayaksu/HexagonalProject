using HexagonalProject.Application.DtoClasses.AppUsers;
using HexagonalProject.Application.PrimaryPorts.AppUserPorts;
using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.AppUserUseCases
{
    public class CreateAppUserUseCase : ICreateAppUserUseCase
    {
        private readonly IAppUserRepository _repository;

        public CreateAppUserUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateAppUserCommand command)
        {
            AppUser appUser = new()
            {
                UserName = command.UserName,
                Email = command.Email,
                PasswordHash = command.PasswordHash,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(appUser);
        }
    }
}
