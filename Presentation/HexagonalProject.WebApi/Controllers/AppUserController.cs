using HexagonalProject.Application.Features.AppUsers.Commands.CreateAppUser;
using HexagonalProject.Application.Features.AppUsers.Commands.DeleteAppUser;
using HexagonalProject.Application.Features.AppUsers.Queries.GetAllAppUsers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HexagonalProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppUserController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AppUserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllAppUsersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAppUserCommand command)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteAppUserCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (!result.Success)
            {
                return NotFound(result);
            }
            
            return Ok(result);
        }
    }
}
