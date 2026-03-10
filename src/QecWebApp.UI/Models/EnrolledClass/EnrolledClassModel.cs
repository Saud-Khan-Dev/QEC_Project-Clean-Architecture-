namespace QecWebApp.UI.Models.EnrolledClass;

public class EnrolledClassModel
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public bool IsActive { get; set; }
}