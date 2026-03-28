namespace Qec.Application.Document.DTOs;

public record DocumentTemplateResponseDto(
    int Id,
      int OrganizationId,
      string DocumentTitle,
      string Description,
      List<Keywords> Keywords,
      DateTime StartingDateTime,
      DateTime EndingDateTime,
      int CreatedByUserId,
      string Role
    );

public record Keywords(
     int Id,
     string Keyword
);
