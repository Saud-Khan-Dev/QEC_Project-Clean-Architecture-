using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Command.Update.UpdateDocumentTemplate;

public  record UpdateDocumentTemplateCommand(UpdateDocumentTemplateDto Dto):IRequest<Result<bool>>;