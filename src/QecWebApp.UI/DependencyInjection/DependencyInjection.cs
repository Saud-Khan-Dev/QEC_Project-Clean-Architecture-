using QecWebApp.UI.Models.ModelMapping.DependencyInjection;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Implementation;

namespace QecWebApp.UI.DependencyInjection;

public static class DependencyInjection
{
  public static IServiceCollection AddAppDependency(this IServiceCollection services, IConfiguration configuration)
  {
    var baseUrl = configuration["ApiSettings:BaseUrl"]!;
    services.AddScoped<IBaseApi, BaseApi>();
    services.AddScoped<IAdminApi, AdminApi>();
    services.AddScoped<IOrganizationApi, OrganizationApi>();
    services.AddScoped<IClassApi, ClassApi>();
    services.AddScoped<IFacultyApi, FacultyApi>();
    services.AddScoped<ICourseApi, CourseApi>();
    services.AddScoped<IAuthApi, AuthApi>();
    services.AddScoped<IStudentApi, StudentApi>();
    services.AddScoped<IAssessmentApi, AssessmentApi>();
    services.AddScoped<IFeedbackApi, FeedbackApi>();
    services.AddScoped<IDocumentApi, DocumentApi>();
    services.AddScoped<IAddressApi, AddressApi>();





    services.AddScoped(_ => new HttpClient
    {
      BaseAddress = new Uri(baseUrl)
    });
    services.AddModelMappings();
    return services;
  }
}  