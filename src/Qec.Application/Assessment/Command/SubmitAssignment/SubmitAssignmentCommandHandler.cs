using System.Numerics;
using MediatR;
using Qec.Application.Common.Interface.Service.AiService;
using Qec.Application.Common.Interface.Service.FileExtractionService;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class SubmitAssignmentCommandHandler(IUserRepository userRepository, IOrganizationRepository organizationRepository, IAssignmentSubmissionRepository assignmentSubmissionRepository, IAssignmentTemplateRepository assignmentTemplateRepository, IFileExtractionService fileExtractionService, IAiService aiService) : IRequestHandler<SubmitAssignmentCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(SubmitAssignmentCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("NO Organization Found");
    }
    var user = await userRepository.GetUserByIdAsync(request.Dto.OrganizationId, request.Dto.SubmittedBy);
    if (user == null || user.Student == null)
    {
      return Result<bool>.Error("NO User Found");
    }
    var assignmentTemplate = await assignmentTemplateRepository.GetAssignmentTemplate(organization.Id, request.Dto.AssessmentId);
    if (assignmentTemplate == null)
    {
      return Result<bool>.Error("NO Assignment Template Found");
    }
    var isSubmitted = await assignmentSubmissionRepository.GetSubmittedAssignment(organization.Id, user.Id, assignmentTemplate.Id);
    if (isSubmitted != null)
    {
      return Result<bool>.Error("Already Submitted");
    }
    using var stream = new MemoryStream(request.Dto.FileBuffer);
    var extractedText = await fileExtractionService.ExtractTextAsync(stream, ".docx");

    var score = await aiService.GetTheSimilarityScoreOfAssignment(extractedText, assignmentTemplate.RelatedContentQuestions);
    var scoreInRange = (score / 100.0) * assignmentTemplate.Assessment.BaseMarks;
    var assignment = new AssignmentSubmission(user.Student.Id, scoreInRange, assignmentTemplate.Id);
    await assignmentSubmissionRepository.SubmitAssignment(assignment);
    await assignmentSubmissionRepository.SaveChangesInAssignmentSubmissionTable();
    return Result<bool>.Ok(true);
  }
}