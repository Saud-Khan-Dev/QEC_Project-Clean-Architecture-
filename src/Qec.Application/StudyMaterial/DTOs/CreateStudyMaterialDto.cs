namespace Qec.Application.StudyMaterial.DTOs;

public record CreateStudyMaterialDto(
  int ClassId,
  string TopicName,
  string MaterialLink,
  string Description
);