using MediatR;
using SliceArchitectureDemo.Data;
using Microsoft.EntityFrameworkCore;
using SliceArchitectureDemo.Features.Users.GetUser;

namespace SliceArchitectureDemo.Features.Users.UpdateUser
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly AppDbContext _context;

        public UpdateUserHandler(AppDbContext context) { _context = context; }

        public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

            if (user == null) throw new KeyNotFoundException($"User with ID {request.Id} not found");

            user.Name = request.Name;
            user.Email = request.Email;

            await _context.SaveChangesAsync(cancellationToken);

            return new UserDto(user.Id, user.Name, user.Email, user.CreatedAt);
        }
    }
}