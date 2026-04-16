using MediatR;
using Qec.Application.Common.Result;

public record UpdateUserDataCommand(int OrganizationId, int UserId, UpdateUserDataDto UpdateInformationDto) : IRequest<Result<bool>>;

