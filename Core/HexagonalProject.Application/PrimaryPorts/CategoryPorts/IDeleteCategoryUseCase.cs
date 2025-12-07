using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.CategoryPorts
{
    public interface IDeleteCategoryUseCase
    {
        Task ExecuteAsync(int id);
    }
}
