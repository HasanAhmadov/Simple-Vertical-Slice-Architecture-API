using MediatR;

namespace SliceArchitectureDemo.Features.Users.DeleteUser
{
    public record DeleteUserCommand(int Id) : IRequest<bool>; 
}