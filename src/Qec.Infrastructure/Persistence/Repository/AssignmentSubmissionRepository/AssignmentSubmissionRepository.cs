using Microsoft.EntityFrameworkCore;
using Qec.Infrastructure.Persistence.Data;

public class AssignmentSubmissionRepository(ApplicationDbContext db) : IAssignmentSubmissionRepository
{
  public async Task<AssignmentSubmission?> GetSubmittedAssignment(int organizationId, int submittedBy, int assignmentTemplateId)
  {
    return await db.AssignmentSubmissions.FirstOrDefaultAsync(a => a.AssignmentTemplate.Assessment.Class.OrganizationId == organizationId && a.AssignmentTemplateId == assignmentTemplateId && a.SubmittedById == submittedBy);
  }

  public async Task<List<AssignmentSubmission>> GetSubmittedAssignments(int organizationId, int classId)
  {
    return await db.AssignmentSubmissions
    .Where(
      a => a.AssignmentTemplate.Assessment.Class.OrganizationId == organizationId
       && a.AssignmentTemplate.Assessment.ClassId == classId
       )
       .ToListAsync();

  }

  public async Task SaveChangesInAssignmentSubmissionTable()
  {
    await db.SaveChangesAsync();
  }

  public async Task SubmitAssignment(AssignmentSubmission assignmentSubmission)
  {

    await db.AssignmentSubmissions.AddAsync(assignmentSubmission);

  }
}