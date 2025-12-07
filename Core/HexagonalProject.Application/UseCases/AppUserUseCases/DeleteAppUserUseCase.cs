using HexagonalProject.Application.PrimaryPorts.AppUserPorts;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.AppUserUseCases
{
    public class DeleteAppUserUseCase : IDeleteAppUserUseCase
    {
        private readonly IAppUserRepository _repository;

        public DeleteAppUserUseCase(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
