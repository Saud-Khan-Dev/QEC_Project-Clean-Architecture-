namespace Qec.Contract.StudyMaterial.DTOs;

public record StudyMaterialRequest(
  int Id,
  int ClassId,
  string TopicName,
  string MaterialLink,
  string Description
);