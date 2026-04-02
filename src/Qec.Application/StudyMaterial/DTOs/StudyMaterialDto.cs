namespace Qec.Application.StudyMaterial.DTOs;

public record StudyMaterialDto(
  int Id,
  int ClassId,
  string TopicName,
  string MaterialLink,
  string Description
);