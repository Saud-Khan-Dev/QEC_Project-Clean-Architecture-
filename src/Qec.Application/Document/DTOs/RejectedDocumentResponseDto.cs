public record RejectedDocumentResponseDto(
  int Id,
  string Comment,
  RejectedDocumentTemplate DocumentTemplate
);

public record RejectedDocumentTemplate(
int Id,
string DocumentTitle
);