using System.Text.Json;
using Microsoft.AspNetCore.Components;

public class CheckingExceptions(IHttpContextAccessor accessor) : DelegatingHandler
{
  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
  {

    try
    {
      var response = await base.SendAsync(request, cancellationToken);
      var context = accessor.HttpContext;
      if (context == null || context.Response.HasStarted)
      {
        return response;
      }

      // 1. Handle 401 Unauthorized
      if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
      {
        context.Response.Redirect("/Unauthorized");
        throw new UnauthorizedAccessException("API Unauthorized - Redirecting.");
      }

      if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
      {
        context.Response.Redirect("/Forbidden");
        return response;
      }

      // 2. Handle 500 Internal Server Error
      if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
      {
        context.Response.Redirect("/Error");
        throw new HttpRequestException("Server-side error occurred (500).", null, System.Net.HttpStatusCode.InternalServerError);
      }


      Console.WriteLine(JsonSerializer.Serialize(response));

      return response;
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Global Handler caught: {ex.Message}");
      throw;
    }
  }

}





