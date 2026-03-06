using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudentRequestRepository;

public interface IStudentRequestRepository
{
    Task<StudentRequest> AddRequestForEnrollment(StudentRequest request);
    Task<List<StudentRequest>> GetRequestsForEnrollment(int organizationId, int classId);
    Task<bool> DeleteRequestForEnrollment(int reqId, int organizationId);
    Task SaveChangesInStudentRequestTable();
}