using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Faculty.Query.GetAllFacultiesByOrgIdQuery;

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
        public async Task<IActionResult> GetFaculty([FromRoute] int organizationId)
        {
            var result = await mediator.Send(new GetAllFacultiesByOrgIdQuery(organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }
    }
}
