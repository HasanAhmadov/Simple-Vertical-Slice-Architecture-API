using MediatR;

namespace SliceArchitectureDemo.Features.Users.GetAllUsers
{
    public record GetAllUsersQuery : IRequest<List<UserSummaryDto>>; 
}