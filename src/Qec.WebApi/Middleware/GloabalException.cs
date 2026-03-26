using System.Text.Json;
using FluentValidation;

namespace Qec.WebApi.Middleware;

public class GloabalException(RequestDelegate next)
{
  public async Task Invoke(HttpContext context)
  {
    try
    {
      await next(context);
    }
    catch (ValidationException e)
    {
      await HandleException(context, e);
    }
    catch (Exception e)
    {
      await HandleException(context, e);
    }
  }

  private Task HandleException(HttpContext context, ValidationException exception)
  {
    context.Response.StatusCode = StatusCodes.Status400BadRequest;
    context.Response.ContentType = "application/json";
    var error = exception.Errors
      .GroupBy(e => e.PropertyName)
      .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage))
      .ToArray();
    var response = new
    {
      message = "Validation Failed",
      error
    };
    return context.Response.WriteAsync(JsonSerializer.Serialize(response));
  }

  private Task HandleException(HttpContext context, Exception e)
  {
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    context.Response.ContentType = "application/json";
    var response = new
    {
      message =e.Message?? "Something went wrong"
    };
    return context.Response.WriteAsync(
      JsonSerializer.Serialize(response)
  );
  }
}