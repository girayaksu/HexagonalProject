using HexagonalProject.Application.PrimaryPorts.ProductPorts;
using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.ProductUseCases
{
    public class GetAllProductsUseCase : IGetAllProductsUseCase
    {
        private readonly IProductRepository _repository;

        public GetAllProductsUseCase(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Product>> ExecuteAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
