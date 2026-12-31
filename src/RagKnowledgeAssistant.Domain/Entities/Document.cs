namespace RagKnowledgeAssistant.Domain.Entities;

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FileName { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public int TotalChunks { get; set; }

    public int EmbeddingDimensions { get; set; }

    public string EmbeddingModel { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<DocumentChunk> Chunks { get; set; }
        = new List<DocumentChunk>();
}