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
    public class GetAllAppUsersUseCase : IGetAllAppUsersUseCase
    {
        private readonly IAppUserRepository _repository;

        public GetAllAppUsersUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AppUser>> ExecuteAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
