using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IStudentRequestRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.StudentRequestRepository;

public class StudentRequestRepository(ApplicationDbContext db) : IStudentRequestRepository
{
  public async Task<StudentRequest?> AddRequestForEnrollment(StudentRequest request)
  {
    var isExist = await db.StudentRequestsForClassEnrollment.FirstOrDefaultAsync(c => c.ClassId == request.ClassId && c.StudentId == request.StudentId && c.OrganizationId == request.OrganizationId);
    if (isExist != null)
    {
      return null;
    }
    var req = await db.StudentRequestsForClassEnrollment.AddAsync(request);
    return req.Entity;
  }

  public async Task<StudentRequest?> DeleteRequestForEnrollment(int organizationId, int reqId)
  {
    var studentRequest =
      await db.StudentRequestsForClassEnrollment.FirstOrDefaultAsync(r =>
        r.Id == reqId && r.OrganizationId == organizationId);
    if (studentRequest == null)
    {
      return null;
    }
    var deleted = db.StudentRequestsForClassEnrollment.Remove(studentRequest);
    return deleted.Entity;
  }

  public async Task<StudentRequest?> GetRequestOfStudentById(int organizationId, int reqId)
  {
    return await db.StudentRequestsForClassEnrollment.FirstOrDefaultAsync(r => r.OrganizationId == organizationId && r.Id == reqId);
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