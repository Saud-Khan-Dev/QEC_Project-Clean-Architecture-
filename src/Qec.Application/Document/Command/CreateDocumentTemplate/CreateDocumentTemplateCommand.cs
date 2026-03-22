using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Command.CreateDocumentTemplate;

public record CreateDocumentTemplateCommand(CreateDocumentTemplateDto Dto) : IRequest<Result<bool>>;