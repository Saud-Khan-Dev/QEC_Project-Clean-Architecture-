using System.Text.Json;
using FluentValidation;
using javax.ws.rs;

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
      await HandleValidation(context, e);
    }
    // catch (ForbiddenException e)
    // {
    //   await HandleForbiddenException(context, e);
    // }
    catch (UnauthorizedAccessException e)
    {
      await HandleUnauthorizedAccessException(context, e);
    }
    catch (Exception e)
    {
      await HandleException(context, e);
    }
  }

  private Task HandleValidation(HttpContext context, ValidationException exception)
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
      message = e.Message ?? "Something went wrong"
    };
    return context.Response.WriteAsync(
      JsonSerializer.Serialize(response)
  );
  }
  private Task HandleForbiddenException(HttpContext context, Exception e)
  {
    context.Response.StatusCode = StatusCodes.Status403Forbidden;
    context.Response.ContentType = "application/json";
    var response = new
    {
      message = e.Message ?? "Attempted to perform an unauthorized operation."
    };
    return context.Response.WriteAsync(
      JsonSerializer.Serialize(response)
  );
  }
  private Task HandleUnauthorizedAccessException(HttpContext context, Exception e)
  {
    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
    context.Response.ContentType = "application/json";
    var response = new
    {
      message = e.Message ?? "Unauthorize"
    };
    return context.Response.WriteAsync(
      JsonSerializer.Serialize(response)
  );
  }
}