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
    public class AppUserRepository : IAppUserRepository
    {
        private readonly MyContext _context;

        public AppUserRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(AppUser appUser)
        {
            await _context.AppUsers.AddAsync(appUser);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var appUser = await _context.AppUsers.FindAsync(id);
            if (appUser != null)
            {
                appUser.DeletedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<AppUser>> GetAllAsync()
        {
            return await _context.AppUsers
                .Where(x => x.DeletedDate == null)
                .Include(x => x.AppUserProfile)
                .ToListAsync();
        }

        public async Task<AppUser> GetByIdAsync(int id)
        {
            return await _context.AppUsers
                .Include(x => x.AppUserProfile)
                .FirstOrDefaultAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}
