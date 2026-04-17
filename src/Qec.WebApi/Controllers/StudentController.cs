using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Users.Student.Command.MakeRequestForClass;
using Qec.Application.Users.Student.Query.GetEnrolledInClass;
using Qec.Application.Users.Student.Query.GetStudentById;
using Qec.Contract.ClassRequest.DTOs;

namespace Qec.WebApi.Controllers
{
    // [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetStudentById()
        {

            var userId = currentUser.CurrentUserId;
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetStudentByIdQuery(organizationId, userId));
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

        [HttpGet("enrolled-in-classes")]
        public async Task<IActionResult> GetEnrolledClasses()
        {
            var userId = currentUser.CurrentUserId;
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetEnrolledInClassQuery(organizationId, userId));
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
