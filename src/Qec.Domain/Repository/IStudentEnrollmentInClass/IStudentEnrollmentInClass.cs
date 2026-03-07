using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudentEnrollmentInClass;

public interface IStudentEnrollmentInClass
{
    Task<StudentEnrollment> AddEnrollment(StudentEnrollment studentEnrollment);
}