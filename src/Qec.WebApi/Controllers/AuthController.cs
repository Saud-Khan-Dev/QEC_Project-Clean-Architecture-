using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Users.Admin.Command.CreateAdmin;
using Qec.Application.Users.Admin.Command.CreateFaculty;
using Qec.Application.Users.Common.StaffLoginQuery;
using Qec.Application.Users.Student.Command.CreateAccount;
using Qec.Application.Users.Student.Query.LoginQuery;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Controllers
{
    [AllowAnonymous]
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
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(result);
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
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(result);
        }

        [HttpPost("staff/login")]
        public async Task<IActionResult> StaffLogin([FromBody] StaffLoginRequest request)
        {
            var query = mapper.Map<StaffLoginQuery>(request);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            var token = result.Value.Token;
            Response.Cookies.Append("AuthToken", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(result);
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
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(result);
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
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddHours(2)
            });
            return Ok(result);
        }


        // Forget Password Controller:-
        [HttpPost("forget")]
        public async Task<ActionResult> ForgetPassword([FromBody] ForgetPasswordRequest request)
        {
            var command = mapper.Map<ForgetPasswordCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }

        [HttpPost("otp-verification")]
        public async Task<ActionResult> OTPVerification([FromBody] VerifyOTPRequest request)
        {
            var command = mapper.Map<VerifyOTPCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }
        [HttpPost("reset-password")]
        public async Task<ActionResult> ResetPassword([FromBody] VerifyOTPRequest request)
        {
            var command = mapper.Map<ResetPasswordCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);

        }
    }
}
