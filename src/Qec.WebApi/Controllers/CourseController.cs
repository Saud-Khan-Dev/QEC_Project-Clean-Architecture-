using javax.management.relation;
using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Course.Command.CreateCourse;
using Qec.Application.Course.Command.DeleteCourse;
using Qec.Application.Course.Command.UpdateCourse;
using Qec.Application.Course.DTOs;
using Qec.Application.Course.Query.GetAllCoursesByCreatorId;
using Qec.Application.Course.Query.GetCourseByClassId;
using Qec.Application.Course.Query.GetCourseById;
using Qec.Contract.Course.DTOs;

namespace Qec.WebApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CourseController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {
        [Authorize(Roles = "Faculty")]
        [HttpPost("create-new-course")]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            var result = await mediator.Send(mapper.Map<CreateCourseCommand>(request));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty,Student")]
        [HttpGet("get-course/{courseId}")]
        public async Task<IActionResult> GetCourseById([FromRoute] int courseId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetCourseByIdQuery(organizationId, courseId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpGet("get-all-courses/{createdById}")]
        public async Task<IActionResult> GetAllCourseByCreatedById([FromRoute] int createdById)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllCoursesByCreatorIdQuery(organizationId, createdById));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [Authorize(Roles = "Faculty,Student")]
        [HttpGet("get-all-class-course/{classId}")]
        public async Task<IActionResult> GetAllCourseByClassById([FromRoute] int classId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetCourseByClassIdQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpPut("edit-courses/{courseId}")]
        public async Task<IActionResult> UpdateCourseById([FromRoute] int courseId, [FromBody] UpdateCourseRequest request)
        {
            int organizationId = currentUser.OrganizationId;
            var dto = request.Adapt<UpdateCourseDto>();
            var command = new UpdateCourseCommand(
                organizationId,
                courseId,
                dto
                );
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [Authorize(Roles = "Faculty")]
        [HttpDelete("delete-courses/{courseId}")]
        public async Task<IActionResult> DeleteCourseById([FromRoute] int courseId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new DeleteCourseCommand(organizationId, courseId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }



    }
}
