using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Document.Command.CreateDocumentTemplate;
using Qec.Contract.Document.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        [HttpPost("create-document-template")]

        public async Task<IActionResult> CreateDocumentTemplate(CreateDocumentTemplateRequest request)
        {
            var command = mapper.Map<CreateDocumentTemplateCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
    }
}
