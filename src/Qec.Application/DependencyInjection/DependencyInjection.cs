using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Qec.Application.Common.Mapping.DependencyInjection;
using Qec.Application.Users.Common.Behavior;

namespace Qec.Application.DependencyInjection;

public static class DependencyInjection
{
  public static IServiceCollection AddApplication(this IServiceCollection services)
  {
    var assembly = typeof(DependencyInjection).Assembly;
    services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assembly));
    services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidatorBehavior<,>));
    services.AddValidatorsFromAssembly(assembly);
    services.AddMapping();
    return services;
  }
}