using MediatR;
using SliceArchitectureDemo.Data;
using Microsoft.EntityFrameworkCore;

namespace SliceArchitectureDemo.Features.Users.DeleteUser
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly AppDbContext _context;

        public DeleteUserHandler(AppDbContext context) { _context = context; }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u
                .Id == request.Id, cancellationToken);

            if (user == null) throw new KeyNotFoundException($"User with ID {request.Id} not found");

            _context.Users.Remove(user);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}