using HexagonalProject.Domain.SecondaryPorts;
using MediatR;

namespace HexagonalProject.Application.Features.AppUsers.Queries.GetAllAppUsers
{
    public class GetAllAppUsersQueryHandler : IRequestHandler<GetAllAppUsersQuery, List<GetAllAppUsersQueryResponse>>
    {
        private readonly IAppUserRepository _repository;

        public GetAllAppUsersQueryHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GetAllAppUsersQueryResponse>> Handle(GetAllAppUsersQuery request, CancellationToken cancellationToken)
        {
            var appUsers = await _repository.GetAllAsync();

            return appUsers.Select(x => new GetAllAppUsersQueryResponse
            {
                Id = x.Id,
                UserName = x.UserName,
                Email = x.Email,
                CreatedDate = x.CreatedDate
            }).ToList();
        }
    }
}
