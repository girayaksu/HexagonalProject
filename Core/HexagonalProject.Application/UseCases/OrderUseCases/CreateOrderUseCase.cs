using HexagonalProject.Application.DtoClasses.Orders;
using HexagonalProject.Application.PrimaryPorts.OrderPorts;
using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.UseCases.OrderUseCases
{
    public class CreateOrderUseCase : ICreateOrderUseCase
    {
        private readonly IOrderRepository _repository;

        public CreateOrderUseCase(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task ExecuteAsync(CreateOrderCommand command)
        {
            Order order = new()
            {
                AppUserId = command.AppUserId,
                ProductId = command.ProductId,
                Quantity = command.Quantity,
                TotalPrice = command.TotalPrice,
                OrderDate = DateTime.Now,
                CreatedDate = DateTime.Now
            };

            await _repository.CreateAsync(order);
        }
    }
}
