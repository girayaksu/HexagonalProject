using HexagonalProject.Application.DtoClasses.Orders;
using HexagonalProject.Application.PrimaryPorts.OrderPorts;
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
    public class OrderController : ControllerBase
    {
        private readonly ICreateOrderUseCase _createOrderUseCase;
        private readonly IGetAllOrdersUseCase _getAllOrdersUseCase;
        private readonly IDeleteOrderUseCase _deleteOrderUseCase;

        public OrderController(
            ICreateOrderUseCase createOrderUseCase,
            IGetAllOrdersUseCase getAllOrdersUseCase,
            IDeleteOrderUseCase deleteOrderUseCase)
        {
            _createOrderUseCase = createOrderUseCase;
            _getAllOrdersUseCase = getAllOrdersUseCase;
            _deleteOrderUseCase = deleteOrderUseCase;
        }

        public record CreateOrderRequest(int AppUserId, int ProductId, int Quantity, decimal TotalPrice);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _getAllOrdersUseCase.ExecuteAsync();
            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            CreateOrderCommand command = new()
            {
                AppUserId = request.AppUserId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                TotalPrice = request.TotalPrice
            };

            await _createOrderUseCase.ExecuteAsync(command);
            return Ok("Order created");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _deleteOrderUseCase.ExecuteAsync(id);
            return Ok("Order deleted");
        }
    }
}
