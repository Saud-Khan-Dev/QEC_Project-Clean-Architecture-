using QecWebApp.UI.Models.StudyMaterial;

namespace QecWebApp.UI.Models.Class;

public class ClassResponseModel
{
  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public int CreatedById { get; set; }
  public string ClassName { get; set; } = string.Empty;

  public IList<StudyMaterial> StudyMaterials { get; set; } = new List<StudyMaterial>();
}

public class StudyMaterial
{
  public int Id { get; set; }
  public int ClassId { get; set; }
  public string TopicName { get; set; } = string.Empty;
  public string MaterialLink { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;
}