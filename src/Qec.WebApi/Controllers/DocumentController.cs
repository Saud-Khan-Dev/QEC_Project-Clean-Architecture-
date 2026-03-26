using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Document.Command.CreateDocumentTemplate;
using Qec.Application.Document.Query.GetAllDocumentTemplate;
using Qec.Contract.Document.DTOs;

namespace Qec.WebApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController(IMediator mediator, ICurrentUser currentUser, IMapper mapper) : ControllerBase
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

        [HttpGet("for-submission")]

        public async Task<IActionResult> GetDocumentTemplateForStudent()
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllDocumentTemplateQuery(organizationId));
            
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

    }
}
