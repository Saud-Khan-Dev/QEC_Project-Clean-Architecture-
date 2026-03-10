using System.Text.Json;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Class.Command.Create;
using Qec.Application.Class.Command.Delete;
using Qec.Application.Class.Command.Update;
using Qec.Application.Class.DTOs;
using Qec.Application.Class.Query.GetAllClassByFacultyId;
using Qec.Application.Class.Query.GetAllClassesByOrgId;
using Qec.Application.Class.Query.GetClassById;
using Qec.Contract.Class.DTOs;

//This Controller Only for Users whos Role is Faculty
namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController(IMapper mapper, IMediator mediator) : ControllerBase
    {
        [HttpPost("create-new-class")]
        public async Task<IActionResult> CreateClass([FromBody] ClassRequest request)
        {
            var command = mapper.Map<CreateClassCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet("{organizationId}/{facultyId}/all-classes")]
        public async Task<IActionResult> GetAllClassesbyFacultyId([FromRoute] int facultyId, [FromRoute] int organizationId)
        {
            var result = await mediator.Send(new GetAllClassByFacultyIdQuery(facultyId, organizationId));



            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [HttpGet("{organizationId}/all-classes")]
        public async Task<IActionResult> GetAllClassesbyOrgId([FromRoute] int facultyId, [FromRoute] int organizationId)
        {
            var result = await mediator.Send(new GetAllClassesByOrgIdQuery(organizationId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [HttpGet("{organizationId}/{classId}/get-class")]
        public async Task<IActionResult> GetClassById([FromRoute] int organizationId, [FromRoute] int classId)
        {

            var result = await mediator.Send(new GetClassByIdQuery(classId, organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpPut("{organizationId}/{classId}update-class")]
        public async Task<IActionResult> UpdateClass([FromRoute] int organizationId, [FromRoute] int classId, [FromBody] ClassRequest request)
        {
            var req = mapper.Map<ClassDto>(request);
            var result = await mediator.Send(new UpdateClassCommand(organizationId, classId, req));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpDelete("{organizationId}/{classId}/delete-class")]
        public async Task<IActionResult> DeleteClass([FromRoute] int organizationId, [FromRoute] int classId)
        {
            Console.WriteLine(JsonSerializer.Serialize(new { organizationId, classId }));

            var result = await mediator.Send(new DeleteCommand(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

    }
}
