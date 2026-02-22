using QecWebApp.UI.Services.Implementation;

namespace QecWebApp.UI.DependencyInjection;

public static class DependencyInjection
{
  public static IServiceCollection AddAppDependency(this IServiceCollection services, IConfiguration configuration)
  {
    var baseUrl = configuration["ApiSettings:BaseUrl"]!;
    services.AddScoped<BaseApi>();
    services.AddScoped<AdminApi>();
    services.AddScoped(_ => new HttpClient
    {
      BaseAddress = new Uri(baseUrl)
    });
    return services;
  }
}