using HexagonalProject.Application.DtoClasses.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.CategoryPorts
{
    public interface ICreateCategoryUseCase
    {
        Task ExecuteAsync(CreateCategoryCommand command);
    }
}
