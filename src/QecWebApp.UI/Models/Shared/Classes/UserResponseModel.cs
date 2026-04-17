namespace QecWebApp.UI.Models.Shared.Classes;

public class UserAuthResponseModel
{
  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
  public string Role { get; set; } = string.Empty;
  public string Token { get; set; } = string.Empty;


}