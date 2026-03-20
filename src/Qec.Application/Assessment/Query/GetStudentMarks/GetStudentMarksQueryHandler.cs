using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentAssessmentRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Assessment.Query.GetStudentMarks;



public class GetStudentMarksQueryHandler(IStudentAssessmentRepository studentAssessmentRepository, IUserRepository userRepository, IOrganizationRepository organizationRepository, IClassRepository classRepository, IMapper mapper) : IRequestHandler<GetStudentMarksQuery, Result<List<GetStudentMarksDto>>>
{
  public async Task<Result<List<GetStudentMarksDto>>> Handle(GetStudentMarksQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.StudentId <= 0 || request.ClassId <= 0)
    {
      return Result<List<GetStudentMarksDto>>.Error("Invalid parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);

    if (organization == null)
    {
      return Result<List<GetStudentMarksDto>>.Error("No organization found");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<List<GetStudentMarksDto>>.Error("No class found");
    }

    var user = await userRepository.GetStudentByIdAsync(organization.Id, request.StudentId);
    if (user == null || user.Student == null)
    {
      return Result<List<GetStudentMarksDto>>.Error("No user found");
    }

    var marks = await studentAssessmentRepository.GetStudentMarks(organization.Id, user.Student.Id, classEntity.Id);

    if (!marks.Any())
    {
      return Result<List<GetStudentMarksDto>>.Error("No data found");
    }

    // var result = marks.Select(m => new GetStudentMarksDto(
    //   m.Id,
    //   m.StudentId,
    //   m.ObtainedMarks,
    //   new AssessmentResponseDto(
    //     m.Assessment.Id,
    //     m.Assessment.AssessmentTitle,
    //     m.Assessment.BaseMarks,
    //     m.Assessment.Category
    //     )
    //   )).ToList();
    return Result<List<GetStudentMarksDto>>.Ok(mapper.Map<List<GetStudentMarksDto>>(marks));
  }
}
