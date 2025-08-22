using MediatR;

namespace SliceArchitectureDemo.Features.Users.CreateUser
{
    public record CreateUserCommand(string Name, string Email) : IRequest<int>;
}