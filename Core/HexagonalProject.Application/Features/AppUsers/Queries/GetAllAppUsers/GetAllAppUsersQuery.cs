using MediatR;

namespace HexagonalProject.Application.Features.AppUsers.Queries.GetAllAppUsers
{
    public class GetAllAppUsersQuery : IRequest<List<GetAllAppUsersQueryResponse>>
    {
    }
}
