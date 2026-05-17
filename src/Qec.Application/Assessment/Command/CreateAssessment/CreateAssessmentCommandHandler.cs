using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Enums.Assessment;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Assessment.Command.CreateAssessment;

public class CreateAssessmentCommandHandler(IClassRepository classRepository, IOrganizationRepository organizationRepository, IAssessmentRepository assessmentRepository, IUserRepository userRepository) : IRequestHandler<CreateAssessmentCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(CreateAssessmentCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var classId = await classRepository.GetClassById(organization.Id, request.Dto.ClassId);
    if (classId == null)
    {
      return Result<bool>.Error("No class found");
    }

    var user = await userRepository.GetFacultyByIdAsync(organization.Id, request.Dto.FacultyId);
    if (user == null || user.Faculty == null)
    {
      return Result<bool>.Error("No user found");

    }

    var assessment = new Domain.Entities.cs.Assessment(request.Dto.AssessmentTitle, classId.Id, request.Dto.BaseMarks, user.Faculty.Id, request.Dto.Category);

    if (request.Dto.Category.Equals(Category.Assignment) && !string.IsNullOrWhiteSpace(request.Dto.AssignmentTemplateQuestions))
    {
      var assignment = new AssignmentTemplate(request.Dto.AssignmentTemplateQuestions);
      assessment.AddAssignmentTemplate(assignment, Category.Assignment);
    }

    var result = await assessmentRepository.CreateAssessment(assessment);
    if (result == null)
    {
      return Result<bool>.Error("Unable to create the Assessment");
    }
    classId.Assessments.Add(assessment);
    await assessmentRepository.SaveChangesInAssessmentTable();
    return Result<bool>.Ok(true);
  }
}