using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Query.LoginQuery;

public record LoginQuery(LoginAccountDto Dto) : IRequest<Result<AuthResponseDto>>;