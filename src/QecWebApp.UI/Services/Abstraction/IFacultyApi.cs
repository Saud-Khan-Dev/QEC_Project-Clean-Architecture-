using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IFacultyApi
{
    Task<ApiResult<AcademicPersonResponseModel>> GetFacultyById(int organization, int facultyId);
    Task<ApiResult<List<AcademicPersonResponseModel>>> GetAllFacultiesByOrgId(int organization, int facultyId);
}