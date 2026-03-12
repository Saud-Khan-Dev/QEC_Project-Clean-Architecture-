using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.UploadMarks;

public record UploadMarksCommand(UploadMarksDto Dto):IRequest<Result<bool>>;