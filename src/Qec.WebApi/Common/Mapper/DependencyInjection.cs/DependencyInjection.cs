using Mapster;
using MapsterMapper;

namespace Qec.WebApi.Common.Mapper.DependencyInjection.cs;

public static class DependencyInjection
{
  public static IServiceCollection AddMappings(this IServiceCollection services)
  {
    var conf = TypeAdapterConfig.GlobalSettings;
    conf.Scan(typeof(DependencyInjection).Assembly);
    services.AddSingleton(conf);
    services.AddTransient<IMapper, ServiceMapper>();
    return services;
  }
}