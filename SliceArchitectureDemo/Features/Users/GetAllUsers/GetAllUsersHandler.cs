using MediatR;
using SliceArchitectureDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace SliceArchitectureDemo.Features.Users.GetAllUsers
{
    public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<UserSummaryDto>>
    {
        private readonly AppDbContext _context;

        public GetAllUsersHandler(AppDbContext context) { _context = context; }

        public async Task<List<UserSummaryDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _context.Users
                .OrderBy(u => u.Name)
                .Select(u => new UserSummaryDto(u.Id, u.Name, u.Email))
                .ToListAsync(cancellationToken);
        }
    }
}