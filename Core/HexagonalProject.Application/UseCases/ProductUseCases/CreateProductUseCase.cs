using HexagonalProject.Application.DtoClasses.Products;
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
    public class CreateProductUseCase : ICreateProductUseCase
    {
        private readonly IProductRepository _repository;

        public CreateProductUseCase(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateProductCommand command)
        {
            Product product = new Product()
            {
                ProductName = command.ProductName,
                UnitPrice = command.UnitPrice,
                CategoryId = command.CategoryId,
                CreatedDate = DateTime.Now
            };
           
            await _repository.CreateAsync(product);
        }
    }
}
