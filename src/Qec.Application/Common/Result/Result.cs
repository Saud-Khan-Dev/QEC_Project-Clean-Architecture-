namespace Qec.Application.Common.Result;

public class Result<T>
{
  public string Message { get; }
  public T Value { get; }
  public bool IsSuccess { get; }


  private Result(T value, bool isSuccess, string message)
  {
    Value = value;
    IsSuccess = isSuccess;
    Message = message;
  }

  public static Result<T> Ok(T value)
  {
    return new Result<T>(value, true, String.Empty);
  }
  public static Result<T> Error(string message)
  {
    return new Result<T>(default!, false, message);
  }

}