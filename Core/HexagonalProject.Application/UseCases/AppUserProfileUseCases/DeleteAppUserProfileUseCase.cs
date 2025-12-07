using HexagonalProject.Application.PrimaryPorts.AppUserProfilePorts;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.AppUserProfileUseCases
{
    public class DeleteAppUserProfileUseCase : IDeleteAppUserProfileUseCase
    {
        private readonly IAppUserProfileRepository _repository;

        public DeleteAppUserProfileUseCase(IAppUserProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
