using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Document.Command.CreateDocumentTemplate;
using Qec.Application.Document.Command.SubmitDocument;
using Qec.Application.Document.Command.SubmitReview;
using Qec.Application.Document.Command.Update.UpdateDocumentTemplate;
using Qec.Application.Document.DTOs;
using Qec.Application.Document.Query.GetAllDocumentTemplate;
using Qec.Application.Document.Query.GetDocumentTemplate;
using Qec.Application.Document.Query.GetSingleDocumentTemplateById;
using Qec.Application.Document.Query.GetSubmittedDocumentsForReview;
using Qec.Contract.Document.DTOs;

namespace Qec.WebApi.Controllers
{
    // [Authorize]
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

        [HttpPut("update-document-template")]

        public async Task<IActionResult> UpdateDocumentTemplate([FromBody] UpdateDocumentTemplateRequest request)
        {
            var command = mapper.Map<UpdateDocumentTemplateCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpGet("{organizationId}/{documentTemplateId}")]

        public async Task<IActionResult> GetDocumentTemplate([FromRoute] int organizationId, [FromRoute] int documentTemplateId)
        {

            var result = await mediator.Send(new GetSingleDocumentTemplateByIdQuery(organizationId, documentTemplateId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpGet("{organizationId}/for-submission")]

        public async Task<IActionResult> GetDocumentTemplateForSubmission([FromRoute] int organizationId)
        {

            var result = await mediator.Send(new GetDocumentTemplateQuery(organizationId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpGet("{organizationId}/all-document-templates")]

        public async Task<IActionResult> GetAllDocumentTemplate([FromRoute] int organizationId)
        {

            var result = await mediator.Send(new GetAllDocumentTemplateQuery(organizationId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpPost("{organizationId}/{userId}/submit")]

        public async Task<IActionResult> SubmitDocument([FromRoute] int organizationId, [FromRoute] int userId, [FromBody] SubmitDocumentRequest request)
        {
            var data = mapper.Map<SubmitDocumentDto>(request);

            var result = await mediator.Send(new SubmitDocumentCommand(organizationId, userId, data));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpGet("{organizationId}/{documentTemplateId}/submissions")]

        public async Task<IActionResult> GetSubmittedDocumentsForReview([FromRoute] int organizationId, [FromRoute] int documentTemplateId)
        {
            var result = await mediator.Send(new GetSubmittedDocumentsForReviewQuery(organizationId, documentTemplateId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [HttpPost("submit-review")]

        public async Task<IActionResult> SubmitDocsReview([FromBody] SubmitReviewRequest request)
        {
            var command = mapper.Map<SubmitReviewCommand>(request);
            var result = await mediator.Send(command);

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }



    }
}
