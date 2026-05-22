using MediatR;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentAssessmentRepository;

namespace Qec.Application.Assessment.Command.UploadMarks;

public class UploadMarksCommandHandler(
    IStudentAssessmentRepository studentAssessmentRepository,
    IAssessmentRepository assessmentRepository,
    IOrganizationRepository organizationRepository,
    IClassRepository classRepository,
    ICurrentUser currentUser
) : IRequestHandler<UploadMarksCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(UploadMarksCommand request, CancellationToken cancellationToken)
  {
    int organizationId = currentUser.OrganizationId;
    var organization = await organizationRepository.GetOrganizationById(organizationId);
    if (organization == null)
      return Result<bool>.Error("No organization found");

    var classEntity = await classRepository.GetClassById(organization.Id, request.Dto.ClassId);
    if (classEntity == null)
      return Result<bool>.Error("No class found");

    var assessment = await assessmentRepository.GetAssessmentsByClassId(organization.Id, classEntity.Id);
    if (assessment == null)
      return Result<bool>.Error("No assessment found");
    var studentAssessments = new List<StudentAssessment>();

    foreach (var mark in request.Dto.StudentMarkDtos)
    {

      var isExist =
        await studentAssessmentRepository.IsStudentAssessmentExist(request.Dto.AssessmentId, mark.StudentId);

      if (isExist)
      {
        await studentAssessmentRepository.UpdateMarks(
            request.Dto.AssessmentId,
            mark.StudentId,
            mark.ObtainedMarks);
      }
      else
      {
        var studentAssessment = new StudentAssessment(
            mark.StudentId,
            request.Dto.AssessmentId,
            mark.ObtainedMarks
        );

        studentAssessments.Add(studentAssessment);
      }

    }

    await studentAssessmentRepository.UploadStudentMarks(studentAssessments);

    await studentAssessmentRepository.SaveChangesInStudentAssessmentTable();

    return Result<bool>.Ok(true);
  }
}