namespace HexagonalProject.Application.Features.AppUsers.Commands.CreateAppUser
{
    public class CreateAppUserCommandResponse
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
