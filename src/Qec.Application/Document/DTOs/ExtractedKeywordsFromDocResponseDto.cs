public record ExtractedKeywordsFromDocResponseDto(
  int DocumentTemplateId,
  Dictionary<string, string> ExtractedKeywordValues
);