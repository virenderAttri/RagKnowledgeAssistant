using Pgvector;

namespace RagKnowledgeAssistant.Infrastructure.Persistence.Entities;

public class DocumentChunkRecord
{
    public Guid Id { get; set; }

    public Guid DocumentId { get; set; }

    public int ChunkIndex { get; set; }

    public int? PageNumber { get; set; }

    public string Content { get; set; } = string.Empty;

    public Vector Embedding { get; set; } = null!;

    public DocumentRecord Document { get; set; } = null!;
}