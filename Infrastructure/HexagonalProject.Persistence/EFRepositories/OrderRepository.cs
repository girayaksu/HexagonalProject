using HexagonalProject.Domain.Entities;
using HexagonalProject.Domain.SecondaryPorts;
using HexagonalProject.Persistence.EFData;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Persistence.EFRepositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly MyContext _context;

        public OrderRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.DeletedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Where(x => x.DeletedDate == null)
                .Include(x => x.AppUser)
                .Include(x => x.Product)
                .ToListAsync();
        }

        public async Task<Order> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(x => x.AppUser)
                .Include(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}
