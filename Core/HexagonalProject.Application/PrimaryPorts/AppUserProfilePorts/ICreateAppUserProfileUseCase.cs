using HexagonalProject.Application.DtoClasses.AppUserProfiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalProject.Application.PrimaryPorts.AppUserProfilePorts
{
    public interface ICreateAppUserProfileUseCase
    {
        Task ExecuteAsync(CreateAppUserProfileCommand command);
    }
}
