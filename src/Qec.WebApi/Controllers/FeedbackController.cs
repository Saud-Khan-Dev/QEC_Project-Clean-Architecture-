using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Feedback.Command.CreateFeedbackTemplate;
using Qec.Application.Feedback.Command.DeActivateFeedback;
using Qec.Application.Feedback.Command.SubmitFeedback;
using Qec.Contract.Feedback.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController(IMediator mediator, IMapper mapper) : ControllerBase
    {
        [HttpPost("create-feedback")]
        public async Task<IActionResult> CreateFeedback([FromBody]CreateFeedbackRequest request)
        {
            var command = mapper.Map<CreateFeedbackTemplateCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpPost("submit-feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody]SubmitFeedbackRequest request)
        {
            var command = mapper.Map<SubmitFeedbackCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }


        [HttpPut("{organizationId}/{feedbackId}/deactivate-feedback")]
        public async Task<IActionResult> DeActivate([FromRoute] int organizationId, [FromRoute] int feedbackId)
        {
            var result = await mediator.Send(new DeActivateFeedbackCommand(organizationId, feedbackId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
    }
}
