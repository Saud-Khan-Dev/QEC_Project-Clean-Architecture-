using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Faculty.Command.RejectStudentRequest;
using Qec.Application.Users.Faculty.Query.GetAllFacultiesByOrgIdQuery;
using Qec.Application.Users.Faculty.Query.GetFacultyByIdQuery;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{organizationId}/all-faculties")]
        public async Task<IActionResult> GetAllFaculties([FromRoute] int organizationId)
        {
            var result = await mediator.Send(new GetAllFacultiesByOrgIdQuery(organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }
        [HttpGet("{organizationId}/{facultyId}")]
        public async Task<IActionResult> GetFacultyById([FromRoute] int organizationId, [FromRoute] int facultyId)
        {
            var result = await mediator.Send(new GetFacultyByIdQuery(organizationId, facultyId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }

        [HttpDelete("{organizationId}/reject-request/{reqId}")]
        public async Task<IActionResult> RejectRequest([FromRoute] int organizationId, [FromRoute] int reqId)
        {
            var result = await mediator.Send(new RejectStudentRequestCommand(organizationId, reqId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

    }
}
