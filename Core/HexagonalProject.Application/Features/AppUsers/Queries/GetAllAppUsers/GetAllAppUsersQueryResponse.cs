namespace HexagonalProject.Application.Features.AppUsers.Queries.GetAllAppUsers
{
    public class GetAllAppUsersQueryResponse
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
