using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Student.Command.MakeRequestForClass;
using Qec.Application.Users.Student.Query.GetAllClasses;
using Qec.Contract.ClassRequest.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        [HttpGet("get-classes/{organizationId}")]
        public async Task<IActionResult> GetAllClasses([FromRoute] int organizationId)
        {
            var command = new GetAllClassesQuery(organizationId);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }



        [HttpPost("make-request-for-class")]
        public async Task<IActionResult> MakeRequestForClass([FromBody] RequestForClassRequest request)
        {
            var command = mapper.Map<MakeRequestForClassCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
    }
}
