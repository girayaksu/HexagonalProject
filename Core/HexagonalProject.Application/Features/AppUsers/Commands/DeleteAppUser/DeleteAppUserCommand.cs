using MediatR;

namespace HexagonalProject.Application.Features.AppUsers.Commands.DeleteAppUser
{
    public class DeleteAppUserCommand : IRequest<DeleteAppUserCommandResponse>
    {
        public int Id { get; set; }
    }
}
