namespace QecWebApp.UI.Models.ClassRequestModel;

public class RequestForClassModel
{
    public int OrganizationId { get; set; }
    public int ClassId { get; set; }
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
}