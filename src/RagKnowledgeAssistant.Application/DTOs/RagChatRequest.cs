namespace RagKnowledgeAssistant.Application.DTOs;

public sealed class RagChatRequest
{
    public string Query { get; set; } = string.Empty;

    public int TopK { get; set; } = 5;
}