using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Users.Admin.Query.GetAdminById;



namespace Qec.WebApi.Controllers
{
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

        //Updating User information only by Admin
        [HttpPut("update-data")]
        public async Task<ActionResult> UpdateData([FromBody] UpdateUserDataRequest request)
        {
            var command = mapper.Map<UpdateUserDataCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


    }
}
