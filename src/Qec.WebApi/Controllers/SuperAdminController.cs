using MediatR;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class SuperAdminController(IMediator mediator) : ControllerBase
{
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