using MediatR;
using Microsoft.AspNetCore.Mvc;
using SliceArchitectureDemo.Features.Users.GetUser;
using SliceArchitectureDemo.Features.Users.CreateUser;
using SliceArchitectureDemo.Features.Users.DeleteUser;
using SliceArchitectureDemo.Features.Users.UpdateUser;
using SliceArchitectureDemo.Features.Users.GetAllUsers;

namespace SliceArchitectureDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator) { _mediator = mediator; }

        [HttpGet("GetAllUsers")]
        public async Task<ActionResult<List<UserSummaryDto>>> GetAllUsers()
        {
            var query = new GetAllUsersQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("GetUserById/{id}")]
        public async Task<ActionResult<UserDto>> GetUser(int id)
        {
            var query = new GetUserQuery(id);
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("CreateUser")]
        public async Task<ActionResult<int>> CreateUser([FromBody] CreateUserCommand command)
        {
            var userId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetUser), new { id = userId }, userId);
        }

        [HttpPut("UpdateUserById/{id}")]
        public async Task<ActionResult<UpdatedUserDto>> UpdateUser(int id, [FromBody] UpdatedUserDto request)
        {
            var command = new UpdateUserCommand(id, request.Name, request.Email);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("DeleteUserById/{id}")]
        public async Task<ActionResult<bool>> DeleteUser(int id)
        {
            var command = new DeleteUserCommand(id);
            var result = await _mediator.Send(command);
            return Ok(result);
        }
    }
}