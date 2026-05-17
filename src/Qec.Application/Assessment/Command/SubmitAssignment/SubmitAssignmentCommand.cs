using MediatR;
using Qec.Application.Common.Result;

public record SubmitAssignmentCommand(SubmitAssignmentDto Dto) : IRequest<Result<bool>>;