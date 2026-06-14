using MediatR;
using Qec.Application.Common.Result;

public record SuperAdminLoginQuery(SuperAdminLoginDto Dto) : IRequest<Result<SuperAdminDtoResponse>>;