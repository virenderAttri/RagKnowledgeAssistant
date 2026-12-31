namespace RagKnowledgeAssistant.Application.DTOs;

public sealed class ExtractedPage
{
    public int? PageNumber { get; set; }

    public string Content { get; set; } = string.Empty;
}