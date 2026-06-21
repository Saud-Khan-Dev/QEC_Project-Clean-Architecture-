using Qec.WebApi.DependecyInjection;
using Qec.WebApi.Middleware;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.ProjectDependency(builder.Configuration);
var app = builder.Build();

app.UseStaticFiles(new StaticFileOptions());
app.UseMiddleware<GloabalException>();
app.UseCors("MyAllowSpecificOrigin");
// app.UseHttpsRedirection();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();
app.MapControllers();
 app.Run();

