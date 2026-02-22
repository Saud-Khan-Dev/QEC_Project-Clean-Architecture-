using Qec.Application.DependencyInjection;
using Qec.Infrastructure.DependencyInjection;
using Qec.WebApi.Common.Mapper.DependencyInjection.cs;

namespace Qec.WebApi.DependecyInjection;

public static class DependencyInjection
{
  public static IServiceCollection ProjectDependency(this IServiceCollection services, IConfiguration configuration)
  {
    services.AddCors(
      options =>
      {
        options.AddPolicy("MyAllowSpecificOrigin", policy =>
        {
          policy.WithOrigins("http://localhost:5000").AllowAnyHeader().AllowAnyMethod();
        });
      }
      );
    services.AddApplication();
    services.AddInfrastructure(configuration);
    services.AddMappings();
    return services;
  }
}