using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentRequestRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Command.MakeRequestForClass;

public class MakeRequestForClassCommandHandler(IOrganizationRepository organizationRepository, IUserRepository userRepository, IClassRepository classRepository, IStudentRequestRepository studentRequestRepository, IMapper mapper) : IRequestHandler<MakeRequestForClassCommand, Result<RequestForClassResponseDto>>
{
  public async Task<Result<RequestForClassResponseDto>> Handle(MakeRequestForClassCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<RequestForClassResponseDto>.Error("No Organization found");
    }
    var student = await userRepository.GetStudentByIdAsync(organization.Id, request.Dto.StudentId);
    if (student == null || student.Student == null)
    {
      return Result<RequestForClassResponseDto>.Error("User not found");
    }
    var classToRequest = await classRepository.GetClassById(organization.Id, request.Dto.ClassId);
    if (classToRequest == null)
    {
      return Result<RequestForClassResponseDto>.Error("No Class found");
    }
    var requestForClass = new StudentRequest(classToRequest.Id, organization.Id, student.Student.Id);
    var result = await studentRequestRepository.AddRequestForEnrollment(requestForClass);
    if (result == null)
    {
      return Result<RequestForClassResponseDto>.Error("Already Requested");
    }
    await studentRequestRepository.SaveChangesInStudentRequestTable();
    return Result<RequestForClassResponseDto>.Ok(mapper.Map<RequestForClassResponseDto>(result));
  }
}