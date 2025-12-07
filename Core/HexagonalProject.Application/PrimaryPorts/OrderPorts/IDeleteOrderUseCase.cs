using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.OrderPorts
{
    public interface IDeleteOrderUseCase
    {
        Task ExecuteAsync(int id);
    }
}
