using MediatR;

namespace SliceArchitectureDemo.Features.Users.GetUser
{
    public record GetUserQuery(int Id) : IRequest<UserDto>;
}