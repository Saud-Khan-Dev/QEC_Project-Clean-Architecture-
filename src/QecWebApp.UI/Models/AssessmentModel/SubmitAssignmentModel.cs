using System.ComponentModel.DataAnnotations;

public class SubmitAssignmentModel
{
 
  public int AssessmentId { get; set; }

  [Required(ErrorMessage = "File content is required.")]
  public byte[] FileBuffer { get; set; } = Array.Empty<byte>();
}