using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudentRequestRepository;

public interface IStudentRequestRepository
{
    Task<StudentRequest?> AddRequestForEnrollment(StudentRequest request);
    Task<StudentRequest?> GetRequestOfStudentById(int organizationId, int reqId);
    Task<List<StudentRequest>> GetRequestsForEnrollment(int organizationId, int classId);
    Task<StudentRequest?> DeleteRequestForEnrollment(int organizationId, int reqId);
    Task SaveChangesInStudentRequestTable();
}