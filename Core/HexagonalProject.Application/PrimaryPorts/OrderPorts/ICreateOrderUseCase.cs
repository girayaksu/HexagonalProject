using HexagonalProject.Application.DtoClasses.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.OrderPorts
{
    public interface ICreateOrderUseCase
    {
        Task ExecuteAsync(CreateOrderCommand command);
    }
}
