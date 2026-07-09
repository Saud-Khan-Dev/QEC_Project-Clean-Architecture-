using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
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
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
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


        [Authorize(Roles = "Admin")]
        [HttpGet("{documentTemplateId}")]

        public async Task<IActionResult> GetDocumentTemplate([FromRoute] int documentTemplateId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetSingleDocumentTemplateByIdQuery(organizationId, documentTemplateId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpGet("for-submission")]

        public async Task<IActionResult> GetDocumentTemplateForSubmission()
        {
            int organizationId = currentUser.OrganizationId;
            string role = currentUser.CurrentUserRole;
            var result = await mediator.Send(new GetDocumentTemplateQuery(organizationId, role));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("all-document-templates")]

        public async Task<IActionResult> GetAllDocumentTemplate()
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllDocumentTemplateQuery(organizationId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize]
        [HttpPost("submit")]

        public async Task<IActionResult> SubmitDocument([FromBody] SubmitDocumentRequest request)
        {
            int userId = currentUser.CurrentUserId;
            int organizationId = currentUser.OrganizationId;
            var data = mapper.Map<SubmitDocumentDto>(request);
            var result = await mediator.Send(new SubmitDocumentCommand(organizationId, userId, data));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [Authorize]
        [HttpPost("check")]

        public async Task<IActionResult> CheckDocument([FromBody] SubmitDocumentRequest request)
        {
            int userId = currentUser.CurrentUserId;
            int organizationId = currentUser.OrganizationId;
            var data = mapper.Map<SubmitDocumentDto>(request);
            var result = await mediator.Send(new CheckDocumentCommand(organizationId, userId, data));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [Authorize(Roles = "Admin")]
        [HttpGet("{documentTemplateId}/submissions")]

        public async Task<IActionResult> GetSubmittedDocumentsForReview([FromRoute] int documentTemplateId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetSubmittedDocumentsForReviewQuery(organizationId, documentTemplateId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [HttpGet("rejected-documents")]

        [Authorize(Roles = "Faculty,Student,Admin")]
        public async Task<IActionResult> GetRejectedDocuments()
        {
            int organizationId = currentUser.OrganizationId;
            int currentUserId = currentUser.CurrentUserId;
            var result = await mediator.Send(new GetRejectedDocumentsQuery(organizationId, currentUserId));

            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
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
