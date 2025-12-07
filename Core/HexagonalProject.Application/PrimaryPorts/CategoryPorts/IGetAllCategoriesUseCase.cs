using HexagonalProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.CategoryPorts
{
    public interface IGetAllCategoriesUseCase
    {
        Task<List<Category>> ExecuteAsync();
    }
}
