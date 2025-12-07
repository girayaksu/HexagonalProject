using HexagonalProject.Application.DtoClasses.AppUserProfiles;
using HexagonalProject.Application.PrimaryPorts.AppUserProfilePorts;
using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.AppUserProfileUseCases
{
    public class CreateAppUserProfileUseCase : ICreateAppUserProfileUseCase
    {
        private readonly IAppUserProfileRepository _repository;

        public CreateAppUserProfileUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateAppUserProfileCommand command)
        {
            AppUserProfile appUserProfile = new()
            {
                AppUserId = command.AppUserId,
                FirstName = command.FirstName,
                LastName = command.LastName,
                PhoneNumber = command.PhoneNumber,
                Address = command.Address,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(appUserProfile);
        }
    }
}
