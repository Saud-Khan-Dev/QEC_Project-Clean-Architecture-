using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Assessment.Command.CreateAssessment;
using Qec.Application.Assessment.Command.CreateOnlineAssessment;
using Qec.Application.Assessment.Command.GenerateMcqsWithAi;
using Qec.Application.Assessment.Command.McqSubmission;
using Qec.Application.Assessment.Command.UploadMarks;
using Qec.Application.Assessment.Query.GetAllAssessmentsByClassId;
using Qec.Application.Assessment.Query.GetMcqAssessmentsForSubmission;
using Qec.Application.Assessment.Query.GetStudentMarks;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Contract.Assessment.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssessmentController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {
        [Authorize(Roles = "Faculty")]
        [HttpPost("create-assessment")]
        public async Task<IActionResult> CreateAssessment([FromBody] CreateAssessmentRequest request)
        {
            var command = mapper.Map<CreateAssessmentCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        [Authorize(Roles = "Student,Faculty")]
        [HttpGet("{classId}/all-assessments")]
        public async Task<IActionResult> GetAllAssessmentsByClassId([FromRoute] int classId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllAssessmentsByClassIdQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpPost("upload-marks")]
        public async Task<IActionResult> UploadMarks([FromBody] UploadMarksRequest request)
        {
            
            var command = mapper.Map<UploadMarksCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Student")]
        [HttpGet("class/{classId}/get-marks/{studentId}")]
        public async Task<IActionResult> GetStudentMarks([FromRoute] int classId, [FromRoute] int studentId)
        {
            int organizationId = currentUser.OrganizationId;

            var result = await mediator.Send(new GetStudentMarksQuery(organizationId, studentId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpPost("create-online-assessment")]
        public async Task<IActionResult> CreateOnlineMcqAssessment([FromBody] CreateOnlineAssessmentMcqRequest request)
        {
            var command = mapper.Map<CreateOnlineAssessmentCommand>(request);
            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [Authorize(Roles = "Student")]
        [HttpGet("{assessmentId}/mcqs")]
        public async Task<IActionResult> GetMcqsAssessment([FromRoute] int assessmentId)
        {
            int organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetMcqAssessmentsForSubmissionQuery(organizationId, assessmentId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Student")]
        [HttpPost("mcqs/submit")]
        public async Task<IActionResult> SubmitMcqs([FromBody] McqSubmissionRequest request)
        {
            var command = mapper.Map<McqSubmissionCommand>(request);

            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        // Generating Mcqs using AI from Content That are Uploaded 
        [Authorize(Roles = "Faculty")]
        [HttpPost("create-mcqs-ai")]

        public async Task<IActionResult> CreateMcqsWithAi([FromBody] CreateMcqsWithAiRequest request)
        {
            var command = mapper.Map<GenerateMcqsWithAiCommand>(request);

            var result = await mediator.Send(command);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


        /// Assignment Portion 
        [Authorize(Roles = "Student")]
        [HttpPost("assignment/submit")]
        public async Task<IActionResult> SubmitAssigment([FromBody] SubmitAssignmentRequest request)
        {
            var organizationId = currentUser.OrganizationId;
            var userId = currentUser.CurrentUserId;

            var data = new SubmitAssignmentDto(
                organizationId,
                userId,
                request.FileBuffer,
                request.AssessmentId
            );
            var result = await mediator.Send(new SubmitAssignmentCommand(data));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }
        [Authorize(Roles = "Student,Faculty")]
        [HttpGet("assignments/{classId}")]
        public async Task<IActionResult> GetAssigments([FromRoute] int classId)
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllAssignmentByClassIdQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpGet("assignment/submissions/{classId}")]
        public async Task<IActionResult> GetSubmittedAssigments([FromRoute] int classId)
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetSubmittedAssignmentsQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


    }

}
