using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Admin.Command.CreateAdmin;
using Qec.Application.Users.Admin.Command.CreateFaculty;
using Qec.Application.Users.Common.StaffLoginQuery;
using Qec.Application.Users.Student.Command.CreateAccount;
using Qec.Application.Users.Student.Query.LoginQuery;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        [HttpPost("staff/create-admin")]
        public async Task<IActionResult> CreateAdmin([FromBody] RegisterAcedamicPersonRequest request)
        {
            var command = mapper.Map<CreateCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var token = result.Value.Token;
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(new
            {
                result.Value.Id,
                result.Value.Email,
                result.Value.Role,
                result.Value.OrganizationId
            });
        }

        [HttpPost("staff/create-faculty")]
        public async Task<IActionResult> CreateFaculty([FromBody] RegisterAcedamicPersonRequest request)
        {
            var command = mapper.Map<CreateFacultyCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var token = result.Value.Token;
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(new
            {
                result.Value.Id,
                result.Value.Email,
                result.Value.Role,
                result.Value.OrganizationId
            });
        }

        [HttpPost("staff/login")]
        public async Task<IActionResult> StaffLogin([FromBody] StaffLoginRequest request)
        {
            var command = mapper.Map<StaffLoginQuery>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var token = result.Value.Token;
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(new
            {
                result.Value.Id,
                result.Value.Email,
                result.Value.Role,
                result.Value.OrganizationId
            });
        }




        [HttpPost("student/create-student-account")]
        public async Task<IActionResult> CreateAccount([FromBody] StudentCreateAccountRequest request)
        {
            var command = mapper.Map<CreateAccountCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var token = result.Value.Token;
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(new
            {
                result.Value.Id,
                result.Value.Email,
                result.Value.Role,
                result.Value.OrganizationId
            });
        }

        [HttpPost("student/login")]
        public async Task<IActionResult> LoginAccount([FromBody] StudentLoginRequest request)
        {
            var command = mapper.Map<LoginQuery>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var token = result.Value.Token!;
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(result);
        }
    }
}
