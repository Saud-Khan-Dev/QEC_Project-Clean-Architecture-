using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Command.SubmitDocument;

public record SubmitDocumentCommand(int OrganizationId, int UserId, SubmitDocumentDto Dto) : IRequest<Result<bool>>;