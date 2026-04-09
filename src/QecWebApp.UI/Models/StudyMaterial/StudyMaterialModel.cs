using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.StudyMaterial;

public class StudyMaterialModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Class is required.")]
    public int ClassId { get; set; }

    [Required(ErrorMessage = "Topic name is required.")]
    [MaxLength(100, ErrorMessage = "Topic name must not exceed 100 characters.")]
    public string TopicName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Material link is required.")]
    [Url(ErrorMessage = "Material link must be a valid URL.")]
    public string MaterialLink { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
    [MaxLength(500, ErrorMessage = "Description must not exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;
}