using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudentEnrollmentInClass;

public interface IStudentEnrollmentInClass
{
    Task<StudentEnrollment> AddEnrollment(StudentEnrollment studentEnrollment);
    Task<List<StudentEnrollment>> GetEnrollment(int organizationId, int studentId);
    Task<List<StudentEnrollment>> GetEnrolledStudentsInClass(int organizationId, int classId);

}