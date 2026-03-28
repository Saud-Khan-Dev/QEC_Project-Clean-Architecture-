using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IDocumentSubmittedRepository;

namespace Qec.Application.Document.Command.SubmitReview;

public class SubmitReviewCommandHandler(IDocumentSubmittedRepository documentSubmittedRepository) : IRequestHandler<SubmitReviewCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(SubmitReviewCommand request, CancellationToken cancellationToken)
  {
    var doc = await documentSubmittedRepository.GetSubmittedDocument(request.Dto.OrganizationId, request.Dto.DocumentTemplateId, request.Dto.SubmittedById);

    if (doc == null)
    {
      return Result<bool>.Error("NO Document Found");
    }

    doc.Comment = request.Dto.Comment;

    if (!request.Dto.IsApproved)
    {
      doc.Reject();
    }
    else
    {
      doc.Approved();
    }

    

    await documentSubmittedRepository.SaveChangesInDocumentSubmitttedTable();

    return Result<bool>.Ok(true);
  }
}