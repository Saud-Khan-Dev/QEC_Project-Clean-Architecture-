using Mapster;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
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
    public class CourseController(IMediator mediator, IMapper mapper) : ControllerBase
    {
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

        [HttpGet("get-course/{organizatioId}/{courseId}")]
        public async Task<IActionResult> GetCourseById([FromRoute] int organizatioId, [FromRoute] int courseId)
        {
            var result = await mediator.Send(new GetCourseByIdQuery(organizatioId, courseId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpGet("get-all-courses/{organizatioId}/{createdById}")]
        public async Task<IActionResult> GetAllCourseByCreatedById([FromRoute] int organizatioId, [FromRoute] int createdById)
        {
            var result = await mediator.Send(new GetAllCoursesByCreatorIdQuery(organizatioId, createdById));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet("get-all-class-course/{organizatioId}/{classId}")]
        public async Task<IActionResult> GetAllCourseByClassById([FromRoute] int organizatioId, [FromRoute] int classId)
        {
            var result = await mediator.Send(new GetCourseByClassIdQuery(organizatioId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpPut("edit-courses/{organizatioId}/{courseId}")]
        public async Task<IActionResult> UpdateCourseById([FromRoute] int organizatioId, [FromRoute] int courseId, [FromBody] UpdateCourseRequest request)
        {
            var dto = request.Adapt<UpdateCourseDto>();
            var command = new UpdateCourseCommand(
                organizatioId,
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

        [HttpDelete("delete-courses/{organizatioId}/{courseId}")]
        public async Task<IActionResult> DeleteCourseById([FromRoute] int organizatioId, [FromRoute] int courseId)
        {
            var result = await mediator.Send(new DeleteCourseCommand(organizatioId, courseId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }



    }
}
