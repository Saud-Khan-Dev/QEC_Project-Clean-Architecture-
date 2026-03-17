using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Feedback.Command.CreateFeedbackTemplate;
using Qec.Application.Feedback.Command.SubmitFeedback;
using Qec.Application.Feedback.Query.GetFeedbackTemplateForFaculties;
using Qec.Application.Feedback.Query.GetFeedbackTemplateForStudents;
using Qec.Application.Feedback.Query.GetSubmittedFeedback;
using Qec.Contract.Feedback.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController(IMediator mediator, IMapper mapper) : ControllerBase
    {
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

        [HttpPost("submit-feedback")]
        public async Task<IActionResult> SubmitFeedback([FromBody] SubmitFeedbackRequest request)
        {
            var command = mapper.Map<SubmitFeedbackCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpGet("{organizationId}/{userId}/students/get-feedback-for-submission")]
        public async Task<IActionResult> GetFeedbackForStudentSubmission([FromRoute] int organizationId, [FromRoute] int userId)
        {
            var query = new GetFeedbackTemplateForStudentsQuery(organizationId, userId);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }
        [HttpGet("{organizationId}/{userId}/faculties/get-feedback-for-submission")]
        public async Task<IActionResult> GetFeedbackForFacultySubmission([FromRoute] int organizationId, [FromRoute] int userId)
        {
            var query = new GetFeedbackTemplateForFacultiesQuery(organizationId, userId);
            var result = await mediator.Send(query);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }

            return Ok(result);
        }

        [HttpGet("{organizationId}/submissions")]
        public async Task<IActionResult> GetSubmittedFeedback(
            [FromRoute] int organizationId,
            [FromQuery] string? sortByRating,
            [FromQuery] string? category,
            [FromQuery] string? sortBydate)
        {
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
