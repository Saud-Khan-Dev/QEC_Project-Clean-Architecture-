using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.ITeachingAssignmentsRepository;

public interface ITeachingAssignmentsRepository
{
    Task<TeachingAssignment?> AddTheAssignment(TeachingAssignment teachingAssignment);
    Task<bool> RemoveTheAssignment(int organizationId, int assignmentId);
    Task<List<TeachingAssignment>> GetAllTeacherAssignments(int organizationId, int facultyId);
    Task<TeachingAssignment?> GetCourseByClassId(int organizationId, int classId);



    Task SaveChangesInTeachingAssignmentTable();

}