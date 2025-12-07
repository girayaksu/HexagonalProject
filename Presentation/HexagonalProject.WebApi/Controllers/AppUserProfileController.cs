using HexagonalProject.Application.DtoClasses.AppUserProfiles;
using HexagonalProject.Application.PrimaryPorts.AppUserProfilePorts;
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
    public class AppUserProfileController : ControllerBase
    {
        private readonly ICreateAppUserProfileUseCase _createAppUserProfileUseCase;
        private readonly IGetAllAppUserProfilesUseCase _getAllAppUserProfilesUseCase;
        private readonly IDeleteAppUserProfileUseCase _deleteAppUserProfileUseCase;

        public AppUserProfileController(
            ICreateAppUserProfileUseCase createAppUserProfileUseCase,
            IGetAllAppUserProfilesUseCase getAllAppUserProfilesUseCase,
            IDeleteAppUserProfileUseCase deleteAppUserProfileUseCase)
        {
            _createAppUserProfileUseCase = createAppUserProfileUseCase;
            _getAllAppUserProfilesUseCase = getAllAppUserProfilesUseCase;
            _deleteAppUserProfileUseCase = deleteAppUserProfileUseCase;
        }

        public record CreateAppUserProfileRequest(int AppUserId, string FirstName, string LastName, string PhoneNumber, string Address);

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var appUserProfiles = await _getAllAppUserProfilesUseCase.ExecuteAsync();
            return Ok(appUserProfiles);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAppUserProfileRequest request)
        {
            CreateAppUserProfileCommand command = new()
            {
                AppUserId = request.AppUserId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address
            };

            await _createAppUserProfileUseCase.ExecuteAsync(command);
            return Ok("AppUserProfile created");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _deleteAppUserProfileUseCase.ExecuteAsync(id);
            return Ok("AppUserProfile deleted");
        }
    }
}
