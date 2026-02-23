using System.Text.Json.Serialization;

namespace QecWebApp.UI.Services.Shared;

public class ApiResult<T>
{
  public string Message { get; }
  public T Value { get; }
  public bool IsSuccess { get; }

[JsonConstructor]
  private ApiResult(T value, bool isSuccess, string message)
  {
    Value = value;
    IsSuccess = isSuccess;
    Message = message;
  }

  public static ApiResult<T> Ok(T value)
  {
    return new ApiResult<T>(value, true, String.Empty);
  }
  public static ApiResult<T> Error(string message)
  {
    return new ApiResult<T>(default, false, message);
  }

}