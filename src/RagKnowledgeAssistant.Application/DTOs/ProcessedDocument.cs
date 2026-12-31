namespace RagKnowledgeAssistant.Application.DTOs;

public sealed class ProcessedDocument
{
    public string FileName { get; set; } = string.Empty;

    public int TotalChunks { get; set; }

    public int EmbeddingDimensions { get; set; }

    public List<DocumentChunk> Chunks { get; set; } = [];
}