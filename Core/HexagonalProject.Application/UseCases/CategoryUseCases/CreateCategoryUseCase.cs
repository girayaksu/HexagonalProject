using HexagonalProject.Application.DtoClasses.Categories;
using HexagonalProject.Application.PrimaryPorts.CategoryPorts;
using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.CategoryUseCases
{
    public class CreateCategoryUseCase : ICreateCategoryUseCase
    {
        private readonly ICategoryRepository _repository;

        public CreateCategoryUseCase(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateCategoryCommand command)
        {
            Category category = new()
            {
                CategoryName = command.Name,
                Description = command.Description
            };

            category.CreatedDate = DateTime.Now;
            await _repository.CreateAsync(category);
        }
    }
}
