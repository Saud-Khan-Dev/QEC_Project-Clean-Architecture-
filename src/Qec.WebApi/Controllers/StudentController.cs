using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Student.Command.MakeRequestForClass;
using Qec.Application.Users.Student.Query.GetEnrolledInClass;
using Qec.Application.Users.Student.Query.GetStudentById;
using Qec.Contract.ClassRequest.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        [HttpGet("{organizationId}/{studentId}")]
        public async Task<IActionResult> GetStudentById([FromRoute] int organizationId, [FromRoute] int studentId)
        {
            var result = await mediator.Send(new GetStudentByIdQuery(organizationId, studentId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet("enrolled-in-classes/{organizationId}/{studentId}")]
        public async Task<IActionResult> GetEnrolledClasses([FromRoute] int organizationId, [FromRoute] int studentId)
        {
            var result = await mediator.Send(new GetEnrolledInClassQuery(organizationId, studentId));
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
