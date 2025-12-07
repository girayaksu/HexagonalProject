using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.ProductPorts
{
    public interface IDeleteProductUseCase
    {
        Task ExecuteAsync(int id);
    }
}
