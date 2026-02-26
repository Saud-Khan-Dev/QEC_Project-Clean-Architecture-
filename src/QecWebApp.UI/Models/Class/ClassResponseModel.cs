namespace QecWebApp.UI.Models.Class;

public class ClassResponseModel
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int CreatedById { get; set; }
    public string ClassName { get; set; } = string.Empty;
}