using System.Text.Json;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IMcqAssessmentOnlineRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Command.CreateOnlineAssessment;

public class CreateOnlineAssessmentCommandHandler(IOrganizationRepository organizationRepository, IAssessmentRepository assessmentRepository, IMcqAssessmentOnlineRepository mcqAssessmentOnlineRepository) : IRequestHandler<CreateOnlineAssessmentCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(CreateOnlineAssessmentCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
        if (organization == null)
        {
            return Result<bool>.Error("No Organization found");
        }

        var assessmentDto = request.Dto.CreateAssessment;
        var mcqsDto = request.Dto.Mcqs;
        var newAssessment = new Domain.Entities.cs.Assessment(
            assessmentDto.AssessmentTitle,
            assessmentDto.ClassId,
            assessmentDto.BaseMarks,
            assessmentDto.FacultyId,
            assessmentDto.Category
        );

        var assessment = await assessmentRepository.CreateAssessment(newAssessment);
        await assessmentRepository.SaveChangesInAssessmentTable();

        var mcqAssessmentOnline = new McqAssessmentOnline(
            organization.Id,
            assessment.Id,
            request.Dto.DurationMinutes,
            request.Dto.TotalQuestions,
            request.Dto.StartTimeUtc,
            request.Dto.EndTimeUtc
        );


        var mcqs = mcqsDto.Select(m => new McqQuestion(
        m.Text,
        m.OptionA,
        m.OptionB,
        m.OptionC,
        m.OptionD,
        m.CorrectOption
    )).ToList();

        mcqAssessmentOnline.AddMcqs(mcqs);

        await mcqAssessmentOnlineRepository.CreateOnlineMcqAssessment(mcqAssessmentOnline);
        await mcqAssessmentOnlineRepository.SaveChangesInMcqTableTask();
        return Result<bool>.Ok(true);
    }
}