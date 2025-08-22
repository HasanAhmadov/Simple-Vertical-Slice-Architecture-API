using MediatR;
using SliceArchitectureDemo.Features.Users.GetUser;

namespace SliceArchitectureDemo.Features.Users.UpdateUser
{
    public record UpdateUserCommand(int Id, string Name, string Email) : IRequest<UserDto>; 
}