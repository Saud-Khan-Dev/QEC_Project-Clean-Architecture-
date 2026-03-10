namespace QecWebApp.UI.Models.ClassRequestModel;

public class AllRequestsForClassResponseModel
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int ClassId { get; set; }
    public string StudentName { get; set; } = string.Empty;
}