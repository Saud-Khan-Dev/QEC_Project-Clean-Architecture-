namespace QecWebApp.UI.Models.Shared;

public class StaffResponseModel
{
  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public string Name { get; set; } = string.Empty;
  public string Email { get; set; } = string.Empty;
}