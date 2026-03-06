using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IStudentRequestRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.StudentRequestRepository;

public class StudentRequestRepository(ApplicationDbContext db) : IStudentRequestRepository
{
  public async Task<StudentRequest> AddRequestForEnrollment(StudentRequest request)
  {
    var req = await db.StudentRequestsForClassEnrollment.AddAsync(request);
    return req.Entity;
  }

  public async Task<bool> DeleteRequestForEnrollment(int reqId, int organizationId)
  {
    var studentRequest =
      await db.StudentRequestsForClassEnrollment.FirstOrDefaultAsync(r =>
        r.Id == reqId && r.OrganizationId == organizationId);
    if (studentRequest == null)
    {
      return false;
    }
    db.StudentRequestsForClassEnrollment.Remove(studentRequest);
    return true;
  }

  public async Task<List<StudentRequest>> GetRequestsForEnrollment(int organizationId, int classId)
  {
    return await db.StudentRequestsForClassEnrollment
      .Where(r => r.ClassId == classId && r.OrganizationId == organizationId).AsNoTracking().ToListAsync();
  }
  public async Task SaveChangesInStudentRequestTable()
  {
    await db.SaveChangesAsync();
  }
}