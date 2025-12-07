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
    public class AppUserProfileRepository : IAppUserProfileRepository
    {
        private readonly MyContext _context;

        public AppUserProfileRepository(MyContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(AppUserProfile appUserProfile)
        {
            await _context.AppUserProfiles.AddAsync(appUserProfile);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var appUserProfile = await _context.AppUserProfiles.FindAsync(id);
            if (appUserProfile != null)
            {
                appUserProfile.DeletedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<AppUserProfile>> GetAllAsync()
        {
            return await _context.AppUserProfiles
                .Where(x => x.DeletedDate == null)
                .Include(x => x.AppUser)
                .ToListAsync();
        }

        public async Task<AppUserProfile> GetByIdAsync(int id)
        {
            return await _context.AppUserProfiles
                .Include(x => x.AppUser)
                .FirstOrDefaultAsync(x => x.Id == id && x.DeletedDate == null);
        }
    }
}
