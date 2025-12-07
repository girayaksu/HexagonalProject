using HexagonalProject.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Domain.SecondaryPorts
{
    public interface IAppUserProfileRepository
    {
        Task<List<AppUserProfile>> GetAllAsync();
        Task<AppUserProfile> GetByIdAsync(int id);
        Task CreateAsync(AppUserProfile appUserProfile);
        Task DeleteAsync(int id);
    }
}
