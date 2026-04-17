using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;

namespace Qec.Application.Users.Common.StaffLoginQuery;

public record StaffLoginQuery(StaffLoginDto Dto) : IRequest<Result<AuthResponseDto>>;