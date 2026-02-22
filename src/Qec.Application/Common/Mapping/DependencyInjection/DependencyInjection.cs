using System.Reflection;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace Qec.Application.Common.Mapping.DependencyInjection;

public static class DependencyInjection
{
  public static IServiceCollection AddMapping(this IServiceCollection services)
  {
    var conf = TypeAdapterConfig.GlobalSettings;
    conf.Scan(Assembly.GetExecutingAssembly());
    services.AddSingleton(conf);
    services.AddScoped<IMapper, ServiceMapper>();
    return services;
  }
}