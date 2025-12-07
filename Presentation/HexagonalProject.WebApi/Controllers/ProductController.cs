using HexagonalProject.Application.DtoClasses.Products;
using HexagonalProject.Application.PrimaryPorts.ProductPorts;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ICreateProductUseCase _createProductUseCase;
        private readonly IGetAllProductsUseCase _getAllProductsUseCase;
        private readonly IDeleteProductUseCase _deleteProductUseCase;

        public ProductController(
            ICreateProductUseCase createProductUseCase,
            IGetAllProductsUseCase getAllProductsUseCase,
            IDeleteProductUseCase deleteProductUseCase)
        {
            _createProductUseCase = createProductUseCase;
            _getAllProductsUseCase = getAllProductsUseCase;
            _deleteProductUseCase = deleteProductUseCase;
        }

        public record CreateProductRequest(string ProductName, decimal UnitPrice, int? CategoryId);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _getAllProductsUseCase.ExecuteAsync();
            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            CreateProductCommand command = new()
            {
                ProductName = request.ProductName,
                UnitPrice = request.UnitPrice,
                CategoryId = request.CategoryId
            };

            await _createProductUseCase.ExecuteAsync(command);
            return Ok("Product created");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _deleteProductUseCase.ExecuteAsync(id);
            return Ok("Product deleted");
        }
    }
}
