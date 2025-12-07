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
    public class GetAllAppUserProfilesUseCase : IGetAllAppUserProfilesUseCase
    {
        private readonly IAppUserProfileRepository _repository;

        public GetAllAppUserProfilesUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AppUserProfile>> ExecuteAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
