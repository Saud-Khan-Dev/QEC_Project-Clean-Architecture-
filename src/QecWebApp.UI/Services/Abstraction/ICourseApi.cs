using Qec.Contract.Course.DTOs;
using QecWebApp.UI.Models.Course;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface ICourseApi
{
    Task<ApiResult<CourseResponseModel>> CreateCourse(CreateCourseRequest request);
    Task<ApiResult<CourseResponseModel>> GetCourseById( int courseId);
    Task<ApiResult<CourseResponseModel>> GetCourseByClassId( int classId);

    Task<ApiResult<List<CourseResponseModel>>> GetAllCourseByCreatedById( int createdById);
    Task<ApiResult<CourseResponseModel>> UpdateCourseById( int courseId, UpdateCourseRequest request);
    Task<ApiResult<bool>> DeleteCourseById( int courseId);
}