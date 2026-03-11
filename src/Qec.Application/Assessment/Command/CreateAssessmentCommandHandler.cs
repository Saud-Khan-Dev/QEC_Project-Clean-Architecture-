using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;

namespace Qec.Application.Assessment.Command;

public class CreateAssessmentCommandHandler(IClassRepository classRepository, IAssessmentRepository assessmentRepository) : IRequestHandler<CreateAssessmentCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(CreateAssessmentCommand request, CancellationToken cancellationToken)
  {
    throw new NotImplementedException();
  }
}