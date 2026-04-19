using System.Text.Json;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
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
    public class FacultyController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("all-faculties")]
        public async Task<IActionResult> GetAllFaculties()
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllFacultiesByOrgIdQuery(organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }

        [Authorize(Roles = "Faculty")]
        [HttpGet]
        public async Task<IActionResult> GetFacultyById()
        {
            int organizationId = currentUser.OrganizationId;
            var userId = currentUser.CurrentUserId;
            var result = await mediator.Send(new GetFacultyByIdQuery(organizationId, userId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }

        [Authorize(Roles = "Faculty")]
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


        [Authorize(Roles = "Faculty")]
        [HttpGet("get-all-request/{reqId}")]
        public async Task<IActionResult> AllRequests([FromRoute] int reqId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllRequestForClassQuery(organizationId, reqId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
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

        [Authorize(Roles = "Faculty")]
        [HttpDelete("reject-request/{reqId}")]
        public async Task<IActionResult> RejectRequest([FromRoute] int reqId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new RejectStudentRequestCommand(organizationId, reqId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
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

        [Authorize(Roles = "Faculty")]
        [HttpGet("{facultyId}/assigned-courses-to-class")]
        public async Task<IActionResult> AssignedCourseToClass([FromRoute] int facultyId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAssignedCoursesToClassQuery(organizationId, facultyId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpDelete("{assignmentId}/remove-assigned-course-to-class")]
        public async Task<IActionResult> RemoveAssignedCourseToClass([FromRoute] int assignmentId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new RemoveTheAssignedCourseToClassCommand(organizationId, assignmentId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpGet("{classId}/enrolled-students")]
        public async Task<IActionResult> GetEnrolledStudentsInClass([FromRoute] int classId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetEnrolledStudentInClassQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
    }
}
