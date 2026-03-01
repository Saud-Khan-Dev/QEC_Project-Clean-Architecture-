using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Course.Command.CreateCourse;

public class CreateCourseCommandHandler(IOrganizationRepository organizationRepository, IUserRepository userRepository, ICourseRepository courseRepository, IMapper mapper) : IRequestHandler<CreateCourseCommand, Result<CourseResponseDto>>
{
  public async Task<Result<CourseResponseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<CourseResponseDto>.Error("Organization Not Found");
    }
    var faculty = await userRepository.GetFacultyByIdAsync(organization.Id, request.Dto.CreatedBy);
    if (faculty == null)
    {
      return Result<CourseResponseDto>.Error("User Not Found");
    }
    var course = new Domain.Entities.cs.Course(
      request.Dto.OrganizationId,
      request.Dto.CourseTitle,
      request.Dto.Description,
      request.Dto.LectureHours,
      request.Dto.LabHours,
      request.Dto.IsElective,
      request.Dto.IsActive,
      request.Dto.CreatedBy
      );
    var response = await courseRepository.AddCourse(course);
    await courseRepository.SaveCourseInTable();
    return Result<CourseResponseDto>.Ok(mapper.Map<CourseResponseDto>(response));
  }
}