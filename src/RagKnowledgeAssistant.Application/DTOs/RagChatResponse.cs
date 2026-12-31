namespace RagKnowledgeAssistant.Application.DTOs;

public sealed class RagChatResponse
{
    public string Answer { get; set; } = string.Empty;

    public List<RagSource> Sources { get; set; } = [];
}

public sealed class RagSource
{
    public Guid DocumentId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public int? PageNumber { get; set; }

    public string Content { get; set; } = string.Empty;

    public double SimilarityScore { get; set; }
}