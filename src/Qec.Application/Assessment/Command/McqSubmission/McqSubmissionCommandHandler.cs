using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IMcqAssessmentOnlineRepository;
using Qec.Domain.Repository.IMcqSubmissionRepository;
using Qec.Domain.Repository.IStudentAssessmentRepository;

namespace Qec.Application.Assessment.Command.McqSubmission;

public class McqSubmissionCommandHandler(IMcqAssessmentOnlineRepository mcqAssessmentOnlineRepository, IMcqSubmissionRepository mcqSubmissionRepository, IStudentAssessmentRepository studentAssessmentRepository) : IRequestHandler<McqSubmissionCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(McqSubmissionCommand request, CancellationToken cancellationToken)
  {

    int score = 0;

    var mcqAssessment = await mcqAssessmentOnlineRepository.GetMcqAssessment(request.Dto.OrganizationId, request.Dto.AssessmentId);

    if (mcqAssessment == null || !mcqAssessment.McqQuestions.Any())
    {
      return Result<bool>.Error("No Assessment found");
    }



    IList<McqSubmissionAnswer> mcqSubmissionAnswers = new List<McqSubmissionAnswer>();

    var mcqs = mcqAssessment.McqQuestions.Where(m => m.McqAssessmentOnlineId == request.Dto.McqAssessmentOnlineId)
      .ToList();

    var mcqsDictFromDb = mcqs.ToDictionary(q => q.Id);


    foreach (var dto in request.Dto.McqSubmissionAnswerDto)
    {

      if (!mcqsDictFromDb.TryGetValue(dto.McqQuestionId, out var question))
        continue;

      bool isCorrect = question.CorrectOption.ToString() == dto.SelectedOption;

      if (isCorrect)
      {
        score += 1;
      }
      var mcqSubmissionAnswer = new McqSubmissionAnswer(
             dto.McqQuestionId,
             dto.SelectedOption,
             isCorrect
         );

      mcqSubmissionAnswers.Add(mcqSubmissionAnswer);
    }
    var mcqSubmission = new Domain.Entities.cs.McqSubmission(
          request.Dto.StudentId,
          request.Dto.McqAssessmentOnlineId,
          obtainedMarks: score
          );

    foreach (var ans in mcqSubmissionAnswers)
    {
      mcqSubmission.McqSubmissionAnswers.Add(ans);
    }
    var submission = await mcqSubmissionRepository.SubmitMcqs(mcqSubmission);
    if (submission)
    {
      return Result<bool>.Error("Already Submitted");
    }
    await mcqAssessmentOnlineRepository.SaveChangesInMcqTableTask();

    var submittedMcq = await mcqSubmissionRepository.GetSubmittedMcq(request.Dto.StudentId, request.Dto.McqAssessmentOnlineId);
    if (submittedMcq == null)
    {
      return Result<bool>.Error("Assessment Not found to get marks");
    }
    var isSubmitted = await studentAssessmentRepository.IsStudentAssessmentExist(request.Dto.StudentId, request.Dto.AssessmentId);

    if (!isSubmitted)
    {
      return Result<bool>.Error("Already submitted");

    }

    var newAssessment = new StudentAssessment(request.Dto.StudentId, request.Dto.AssessmentId, obtainedMarks:score);

    await studentAssessmentRepository.AddStudentAssessment(newAssessment);
    await studentAssessmentRepository.SaveChangesInStudentAssessmentTable();

    return Result<bool>.Ok(true);
  }
}