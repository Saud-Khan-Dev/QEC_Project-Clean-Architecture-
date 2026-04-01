using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Users.Admin.Query.GetAdminById;



namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IMediator mediator, ICurrentUser currentUser) : ControllerBase
    {

        [HttpGet("get-admin")]
        public async Task<ActionResult> GetAdminById()
        {
            var userId = currentUser.CurrentUserId;
            var organizationId = currentUser.OrganizationId;


            Console.WriteLine($"The Admin Id === {userId}\nOrganization Id === {organizationId}");

            var query = new GetAdminByIdQuery(organizationId, userId);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

    }
}
