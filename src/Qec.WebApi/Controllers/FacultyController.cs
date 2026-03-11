using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Faculty.Command.AcceptStudentRequest;
using Qec.Application.Users.Faculty.Command.AssignCourseToClass;
using Qec.Application.Users.Faculty.Command.RejectStudentRequest;
using Qec.Application.Users.Faculty.Command.RemoveTheAssignedCourseToClass;
using Qec.Application.Users.Faculty.Query.GetAllFacultiesByOrgIdQuery;
using Qec.Application.Users.Faculty.Query.GetAllRequestForClass;
using Qec.Application.Users.Faculty.Query.GetAssignedCoursesToClass;
using Qec.Application.Users.Faculty.Query.GetEnrolledStudentInClass;
using Qec.Application.Users.Faculty.Query.GetFacultyByIdQuery;
using Qec.Contract.ClassRequest.DTOs;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController(IMediator mediator, IMapper mapper) : ControllerBase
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

        [HttpGet("{organizationId}/get-all-request/{reqId}")]
        public async Task<IActionResult> AllRequests([FromRoute] int organizationId, [FromRoute] int reqId)
        {
            var result = await mediator.Send(new GetAllRequestForClassQuery(organizationId, reqId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpPost("accpet-request")]
        public async Task<IActionResult> AccpetRequest([FromBody] AcceptClassRequest request)
        {
            var command = mapper.Map<AcceptStudentRequestCommand>(request);
            var result = await mediator.Send(command);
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

        [HttpPost("assign-course-to-class")]
        public async Task<IActionResult> AssignCourseToClass([FromBody] AssignCourseToClassRequest request)
        {
            var command = mapper.Map<AssignCourseToClassCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [HttpGet("{organizationId}/{facultyId}/assigned-courses-to-class")]
        public async Task<IActionResult> AssignedCourseToClass([FromRoute] int organizationId, [FromRoute] int facultyId)
        {
            var result = await mediator.Send(new GetAssignedCoursesToClassQuery(organizationId, facultyId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpDelete("{organizationId}/{assignmentId}/remove-assigned-course-to-class")]
        public async Task<IActionResult> RemoveAssignedCourseToClass([FromRoute] int organizationId, [FromRoute] int assignmentId)
        {

            var result = await mediator.Send(new RemoveTheAssignedCourseToClassCommand(organizationId, assignmentId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet("{organizationId}/{classId}/enrolled-students")]
        public async Task<IActionResult> GetEnrolledStudentsInClass([FromRoute] int organizationId, [FromRoute] int classId)
        {
            var result = await mediator.Send(new GetEnrolledStudentInClassQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }



    }
}
