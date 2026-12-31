namespace RagKnowledgeAssistant.Application.DTOs;

public sealed class DocumentUploadResponse
{
    public string FileName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public int TotalChunks { get; set; }

    public int EmbeddingDimensions { get; set; }
}