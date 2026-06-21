using System.Text;
using System.Threading.RateLimiting;
using Grpc.Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.DependencyInjection;
using Qec.Infrastructure.DependencyInjection;
using Qec.WebApi.Common.Mapper.DependencyInjection.cs;
using Qec.WebApi.Services.CurrentUser;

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
          policy.WithOrigins(configuration["UI_URL"]!)
           .AllowAnyHeader()
           .AllowAnyMethod()
           .AllowCredentials();
        });
      }
      );

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
      .AddJwtBearer(options =>
      {
        options.TokenValidationParameters = new TokenValidationParameters()
        {
          ValidateIssuer = true,
          ValidIssuer = configuration["Jwt:Issuer"],

          ValidateAudience = true,
          ValidAudience = configuration["Jwt:Audience"],

          ValidateLifetime = true,

          IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!)
        ),

          ValidateIssuerSigningKey = true,
        };

        options.Events = new JwtBearerEvents
        {
          OnMessageReceived = context =>
      {
        var token = context.Request.Cookies["AuthToken"];

        if (!string.IsNullOrEmpty(token))
        {
          context.Token = token;
        }

        return Task.CompletedTask;
      }
        };
      });

    services.AddRateLimiter(opt =>
    {
      opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
      opt.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
context =>
{
  var userId = context.User
                   .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                   ?.Value
                   ?? "anonymous";
  return RateLimitPartition.GetSlidingWindowLimiter(
partitionKey: userId, factory: _ => new SlidingWindowRateLimiterOptions
{
  PermitLimit = 100,
  Window = TimeSpan.FromMinutes(1),
  SegmentsPerWindow = 6,
  QueueLimit = 0
}
  );
}
      );
    });

    services.AddApplication();
    services.AddInfrastructure(configuration);
    services.AddHttpContextAccessor();
    services.AddMappings();
    services.AddScoped<ICurrentUser, CurrentUser>();
    return services;
  }
}