using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentRequestRepository;

namespace Qec.Application.Users.Faculty.Query.GetAllRequestForClass;

public class GetAllRequestForClassQueryHandler(IStudentRequestRepository studentRequestRepository, IOrganizationRepository organizationRepository, IMapper mapper) : IRequestHandler<GetAllRequestForClassQuery, Result<List<AllRequestsForClassResponseDto>>>
{
  public async Task<Result<List<AllRequestsForClassResponseDto>>> Handle(GetAllRequestForClassQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<AllRequestsForClassResponseDto>>.Error("No Organization found");
    }
    var requests = await studentRequestRepository.GetRequestsForEnrollment(request.OrganizationId, request.ClassId);
    if (!requests.Any())
    {
      return Result<List<AllRequestsForClassResponseDto>>.Error("No Requests");
    }

    return Result<List<AllRequestsForClassResponseDto>>.Ok(mapper.Map<List<AllRequestsForClassResponseDto>>(requests));

  }
}