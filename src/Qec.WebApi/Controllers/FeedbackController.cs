using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Feedback.Command.CreateFeedbackTemplate;
using Qec.Application.Feedback.Command.SubmitFeedback;
using Qec.Application.Feedback.Dtos;
using Qec.Application.Feedback.Query.GetFeedbackTemplateForFaculties;
using Qec.Application.Feedback.Query.GetSubmittedFeedback;
using Qec.Contract.Feedback.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("create-feedback")]
        public async Task<IActionResult> CreateFeedback([FromBody] CreateFeedbackRequest request)
        {

            var command = mapper.Map<CreateFeedbackTemplateCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [Authorize]
        [HttpPost("submit-feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] SubmitFeedbackRequest request)
        {
            var userId = currentUser.CurrentUserId;
            var organizationId = currentUser.OrganizationId;
            var data = mapper.Map<SubmitFeedbackDto>(request);
            var result = await mediator.Send(new SubmitFeedbackCommand(organizationId, userId, data));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [Authorize]
        [HttpGet("get-feedback-for-submission")]
        public async Task<IActionResult> GetFeedbackForFacultySubmission()
        {
            int organizationId = currentUser.OrganizationId;
            int userId = currentUser.CurrentUserId;
            string role = currentUser.CurrentUserRole;
            var query = new GetFeedbackTemplateQuery(organizationId, userId, role);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("submissions")]
        public async Task<IActionResult> GetSubmittedFeedback(
            [FromQuery] string? sortByRating,
            [FromQuery] string? category,
            [FromQuery] string? sortBydate)
        {
            int organizationId = currentUser.OrganizationId;
            var query = new GetSubmittedFeedbackQuery(organizationId, sortByRating, category, sortBydate);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }



    }
}
