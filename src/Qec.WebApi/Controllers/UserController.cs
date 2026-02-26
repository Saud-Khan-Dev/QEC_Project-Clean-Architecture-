using System.Text.Json;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Admin.Command.CreateAdmin;
using Qec.Application.Users.Admin.Query.GetAdminById;
using Qec.Application.Users.Faculty.Command.CreateFaculty;
using Qec.Contract.User.DTOs;


//This Controller will only Use by Admin(Whos Role is Role.admin) For Registering the Acedamic System Persons 
namespace Qec.WebApi.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMapper mapper, IMediator mediator) : ControllerBase
    {
        [HttpPost("create-admin")]
        public async Task<IActionResult> CreateAdmin([FromBody] RegisterAcedamicPersonRequest request)
        {
            var command = mapper.Map<CreateCommand>(request);
            var result = await mediator.Send(command);
            Console.WriteLine(JsonSerializer.Serialize(result));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPost("create-faculty")]
        public async Task<IActionResult> CreateFaculty([FromBody] RegisterAcedamicPersonRequest request)
        {
            var command = mapper.Map<CreateFacultyCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpGet("get-admin/{adminId}")]
        public async Task<ActionResult> GetAdminById([FromRoute] int adminId)
        {
            if (adminId <= 0)
            {
                return BadRequest("Invalid Id");

            }
            var query = new GetAdminByIdQuery(adminId);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


    }
}
