using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Organization.Command.Create;
using Qec.Application.Organization.Query.GetAllOrganizations;
using Qec.Application.Organization.Query.GetOrganizationById;
using Qec.Contract.Organization.DTOs;

namespace Qec.WebApi.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationController(IMapper mapper, IMediator mediator, ICurrentUser currentUser) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("create-new-organization")]
        public async Task<IActionResult> CreateOrganization([FromBody] CreateOrganizationRequest request)
        {
            var command = mapper.Map<CreateOrganizationCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpGet("get-organization")]
        public async Task<IActionResult> GetOrganization()
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetOrganizationByIdQuery(organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        
        [AllowAnonymous]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllOrganizations()
        {
            var result = await mediator.Send(new GetAllOrganizationsQuery());
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
    }
}
