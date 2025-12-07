using HexagonalProject.Application.DtoClasses.Categories;
using HexagonalProject.Application.PrimaryPorts.CategoryPorts;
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
    public class CategoryController : ControllerBase
    {
        private readonly ICreateCategoryUseCase _createCategoryUseCase;
        private readonly IGetAllCategoriesUseCase _getAllCategoriesUseCase;
        private readonly IDeleteCategoryUseCase _deleteCategoryUseCase;

        public CategoryController(
            ICreateCategoryUseCase createCategoryUseCase,
            IGetAllCategoriesUseCase getAllCategoriesUseCase,
            IDeleteCategoryUseCase deleteCategoryUseCase)
        {
            _createCategoryUseCase = createCategoryUseCase;
            _getAllCategoriesUseCase = getAllCategoriesUseCase;
            _deleteCategoryUseCase = deleteCategoryUseCase;
        }

        public record CreateCategoryRequest(string Name, string Description);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _getAllCategoriesUseCase.ExecuteAsync();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
        {
            CreateCategoryCommand command = new()
            {
                Name = request.Name,
                Description = request.Description
            };

            await _createCategoryUseCase.ExecuteAsync(command);
            return Ok("Category created");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _deleteCategoryUseCase.ExecuteAsync(id);
            return Ok("Category deleted");
        }
    }
}
