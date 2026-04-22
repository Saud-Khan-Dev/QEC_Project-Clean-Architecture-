using javax.management.relation;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Users.Admin.Query.GetAdminById;



namespace Qec.WebApi.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IMediator mediator, ICurrentUser currentUser, IMapper mapper) : ControllerBase
    {

        [HttpGet("get-admin")]
        public async Task<ActionResult> GetAdminById()
        {
            var userId = currentUser.CurrentUserId;
            var organizationId = currentUser.OrganizationId;
            var query = new GetAdminByIdQuery(organizationId, userId);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDataRequest request)
        {
            int organizationId = currentUser.OrganizationId;
            int userId = currentUser.CurrentUserId;
            var data = mapper.Map<UpdateUserDataDto>(request);
            var result = await mediator.Send(new UpdateUserDataCommand(organizationId, userId, data));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }

        [HttpDelete("remove-user/{userId}")]
        public async Task<IActionResult> RemoveUser([FromRoute] int userId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new RemoveUserCommand(organizationId, userId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }



    }
}
