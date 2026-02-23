using System.Reflection;
using Mapster;
using MapsterMapper;

namespace QecWebApp.UI.Models.ModelMapping.DependencyInjection;

public static class DependencyInjection
{
  public static IServiceCollection AddModelMappings(this IServiceCollection services)
  {
    var config = TypeAdapterConfig.GlobalSettings;
    config.Scan(Assembly.GetExecutingAssembly());
    services.AddSingleton(config);
    services.AddScoped<IMapper, ServiceMapper>();
    return services;
  }
}