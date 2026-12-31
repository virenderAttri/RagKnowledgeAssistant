namespace RagKnowledgeAssistant.Application.DTOs;

public sealed class DocumentChunk
{
    public int ChunkIndex { get; set; }

    public int? PageNumber { get; set; }

    public string Content { get; set; } = string.Empty;

    public float[] Embedding { get; set; } = [];
}