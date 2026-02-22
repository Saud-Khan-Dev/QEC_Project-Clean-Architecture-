using QecWebApp.UI.Services.Abstraction;

namespace QecWebApp.UI.Services.Implementation;

public class BaseApi(IConfiguration configuration) : IBaseApi
{
  public string GetBaseUrl => configuration["ApiSettings:BaseUrl"]!;
}