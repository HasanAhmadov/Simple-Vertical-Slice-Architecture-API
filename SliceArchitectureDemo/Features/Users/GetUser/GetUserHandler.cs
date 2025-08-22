using MediatR;
using SliceArchitectureDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace SliceArchitectureDemo.Features.Users.GetUser
{
    public class GetUserHandler : IRequestHandler<GetUserQuery, UserDto>
    {
        private readonly AppDbContext _context;

        public GetUserHandler(AppDbContext context) { _context = context; }

        public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (user == null) throw new KeyNotFoundException($"User with ID {request.Id} not found");

            return new UserDto(user.Id, user.Name, user.Email, user.CreatedAt);
        }
    }
}