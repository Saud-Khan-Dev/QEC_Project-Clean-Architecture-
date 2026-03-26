using MediatR;
using Qec.Application.Address.DTO;
using Qec.Application.Common.Result;

namespace Qec.Application.Address.Query.GetAddressById;

public record GetAddressByIdQuery(int OrganizationId) : IRequest<Result<AddressResponseDto>>;