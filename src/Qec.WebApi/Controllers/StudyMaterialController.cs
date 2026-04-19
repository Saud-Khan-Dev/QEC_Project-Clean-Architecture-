using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.StudyMaterial.Command.CreateStudyMaterial;
using Qec.Application.StudyMaterial.Command.DeleteStudyMaterial;
using Qec.Application.StudyMaterial.Command.UpdateStudyMaterial;
using Qec.Application.StudyMaterial.DTOs;
using Qec.Application.StudyMaterial.Query.GetAllStudyMaterial;
using Qec.Application.StudyMaterial.Query.GetStudyMaterial;
using Qec.Contract.StudyMaterial.DTOs;

namespace Qec.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyMaterialController(IMediator mediator, IMapper mapper, ICurrentUser currentUser) : ControllerBase
    {
        [Authorize(Roles = "Faculty")]
        [HttpPost("create-study-material")]
        public async Task<IActionResult> CreateStudyMaterial([FromBody] CreateStudyMaterialRequest request)
        {
            var organizationId = currentUser.OrganizationId;
            var data = mapper.Map<CreateStudyMaterialDto>(request);
            var result = await mediator.Send(new CreateStudyMaterialCommand(data, organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpPut("update-study-material")]
        public async Task<IActionResult> UpdateStudyMaterial([FromBody] StudyMaterialRequest request)
        {
            var organizationId = currentUser.OrganizationId;
            var data = mapper.Map<StudyMaterialDto>(request);
            var result = await mediator.Send(new UpdateStudyMaterialCommand(data, organizationId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Student,Faculty")]
        [HttpGet("all/{classId}")]
        public async Task<IActionResult> GetAllStudyMaterial([FromRoute] int classId)
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetAllStudyMaterialQuery(organizationId, classId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpGet("{classId}/{studyMaterialId}")]
        public async Task<IActionResult> GetStudyMaterial([FromRoute] int classId, [FromRoute] int studyMaterialId)
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new GetStudyMaterialQuery(organizationId, classId, studyMaterialId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [Authorize(Roles = "Faculty")]
        [HttpDelete("{classId}/{studyMaterialId}")]
        public async Task<IActionResult> DeleteStudyMaterial([FromRoute] int classId, [FromRoute] int studyMaterialId)
        {
            var organizationId = currentUser.OrganizationId;
            var result = await mediator.Send(new DeleteStudyMaterialCommand(organizationId, classId, studyMaterialId));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }


    }
}
