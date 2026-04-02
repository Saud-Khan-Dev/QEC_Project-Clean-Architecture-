namespace Qec.Contract.StudyMaterial.DTOs;

public record CreateStudyMaterialRequest(
  int ClassId,
  string TopicName,
  string MaterialLink,
  string Description
  
    );