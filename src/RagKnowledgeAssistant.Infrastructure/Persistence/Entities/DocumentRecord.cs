using Pgvector;

namespace RagKnowledgeAssistant.Infrastructure.Persistence.Entities;

public class DocumentRecord
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public int TotalChunks { get; set; }

    public int EmbeddingDimensions { get; set; }

    public string EmbeddingModel { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<DocumentChunkRecord> Chunks { get; set; }
        = new List<DocumentChunkRecord>();
}