using Qec.WebApi.DependecyInjection;
using Qec.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.ProjectDependency(builder.Configuration);
var app = builder.Build();
app.UseMiddleware<GloabalException>();
app.UseHttpsRedirection();
app.UseCors("MyAllowSpecificOrigin");
app.UseAuthentication();
app.UseAuthentication();
app.MapControllers();
app.Run();

