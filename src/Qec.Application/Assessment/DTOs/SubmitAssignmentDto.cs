public record SubmitAssignmentDto(
   int OrganizationId, 
   int SubmittedBy,
   byte[] FileBuffer,
   int AssessmentId
 );