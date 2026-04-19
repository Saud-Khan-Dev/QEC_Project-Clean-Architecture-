using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Address.Command.AddAddress;
using Qec.Application.Address.Command.Update;
using Qec.Application.Address.DTO;
using Qec.Application.Address.Query.GetAddressById;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Contract.Address.DTOs;

namespace Qec.WebApi.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController(IMediator mediator, ICurrentUser currentUser, IMapper mapper) : ControllerBase
    {
        [HttpPost("add-address")]
        public async Task<IActionResult> AddAddress([FromBody] AddressRequest request)
        {
            var command = mapper.Map<AddAddressCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAddress()
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAddressByIdQuery(organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpPut("update-address")]
        public async Task<IActionResult> UpdateAddress([FromBody] UpdateAddressRequest request)
        {
            var data = mapper.Map<UpdateAddressDto>(request);
            var result = await mediator.Send(new UpdateAddressCommand(data));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
    }
}
