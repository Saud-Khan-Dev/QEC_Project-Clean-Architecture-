using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.AssessmentRepository;

public class AssessmentRepository(ApplicationDbContext db) : IAssessmentRepository
{
  public async Task<Assessment?> CreateAssessment(Assessment assessment)
  {
    var assess = await db.Assessments.AddAsync(assessment);
    return assess.Entity;
  }
}