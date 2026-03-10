using Qec.Contract.Course.DTOs;
using QecWebApp.UI.Models.Course;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface ICourseApi
{
    Task<ApiResult<CourseResponseModel>> CreateCourse(CreateCourseRequest request);
    Task<ApiResult<CourseResponseModel>> GetCourseById(int organizatioId, int courseId);
    Task<ApiResult<CourseResponseModel>> GetCourseByClassId(int organizatioId, int classId);

    Task<ApiResult<List<CourseResponseModel>>> GetAllCourseByCreatedById(int organizatioId, int createdById);
    Task<ApiResult<CourseResponseModel>> UpdateCourseById(int organizatioId, int courseId, UpdateCourseRequest request);
    Task<ApiResult<bool>> DeleteCourseById(int organizatioId, int courseId);
}