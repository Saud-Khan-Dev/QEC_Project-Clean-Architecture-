using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Organization.Query.GetAllOrganizations;


[Authorize(Roles = "SuperAdmin")]
[Route("api/[controller]")]
[ApiController]
public class SuperAdminController(IMediator mediator, IMapper mapper) : ControllerBase
{

  [HttpPost("login")]
  public async Task<IActionResult> StaffLogin([FromBody] SuperAdminLoginRequest request)
  {
    var query = mapper.Map<SuperAdminLoginQuery>(request);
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


  [HttpGet("organizations")]
  public async Task<IActionResult> GetAllOrganizations()
  {
    var result = await mediator.Send(new GetAllOrganizationsQuery());
    if (!result.IsSuccess)
    {
      return BadRequest(result.Message);
    }
    return Ok(result);
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> RemoveOrganization([FromRoute] int id)
  {
    var command = new DeleteOrganizationCommand(id);
    var result = await mediator.Send(command);
    if (!result.IsSuccess)
    {
      return BadRequest(result.Message);
    }
    return Ok(result);
  }
}