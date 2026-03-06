using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

using Qec.Application.Users.Admin.Query.GetAdminById;



namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IMapper mapper, IMediator mediator) : ControllerBase
    {

        [HttpGet("get-admin/{organizationId}/{adminId}")]
        public async Task<ActionResult> GetAdminById([FromRoute] int adminId, [FromRoute] int organizationId)
        {
            var query = new GetAdminByIdQuery(organizationId, adminId);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

    }
}
