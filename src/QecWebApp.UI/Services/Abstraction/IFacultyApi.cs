using Qec.Contract.ClassRequest.DTOs;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.ClassRequestModel;
using QecWebApp.UI.Models.Course;
using QecWebApp.UI.Models.EnrolledClass;
using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IFacultyApi
{
    Task<ApiResult<AcademicPersonResponseModel>> GetFacultyById(int organizationId, int facultyId);
    Task<ApiResult<List<AcademicPersonResponseModel>>> GetAllFacultiesByOrgId(int organizationId, int facultyId);
    Task<ApiResult<List<AllRequestsForClassResponseModel>>> GetAllRequestForClass(int organizationId, int classId);
    Task<ApiResult<bool>> AcceptRequestForClass(AcceptClassRequest request);
    Task<ApiResult<bool>> RejectRequestForClass(int organizationId, int reqId);
    Task<ApiResult<bool>> AssignCourseToClass(AssignCourseToClassRequest request);
    Task<ApiResult<List<AssignedCourseToClassModel>>> GetAssignedCoursesToClass(int organizationId, int facultyId);
    Task<ApiResult<bool>> DeleteAssignedCourse(int organizationId, int assignmentId);
    Task<ApiResult<List<EnrolledStudentModel>>> GetEnrolledStudentInClass(int organizationId, int classId);

}