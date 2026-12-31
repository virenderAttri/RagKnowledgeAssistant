using Microsoft.EntityFrameworkCore;
using Pgvector;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Infrastructure.Persistence.Entities;

namespace RagKnowledgeAssistant.Infrastructure.Persistence.Repositories;

public sealed class DocumentRepository(RagKnowledgeDbContext context) : IDocumentRepository
{
    private readonly RagKnowledgeDbContext _context = context;

    public async Task<Guid> SaveAsync(
        ProcessedDocument document,
        string embeddingModel,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (document.Chunks == null || document.Chunks.Count == 0)
            throw new ArgumentException("Document must contain at least one chunk.");

        if (string.IsNullOrWhiteSpace(embeddingModel))
            throw new ArgumentException("Embedding model is required.");

        if (document.EmbeddingDimensions <= 0)
            throw new ArgumentException("Invalid embedding dimensions.");

        if (document.TotalChunks != document.Chunks.Count)
            throw new ArgumentException("TotalChunks does not match the actual chunk count.");

        // Validate all embeddings before writing anything.
        foreach (var chunk in document.Chunks)
        {
            if (chunk.Embedding == null ||
                chunk.Embedding.Length != document.EmbeddingDimensions)
            {
                throw new ArgumentException(
                    $"Invalid embedding for chunk {chunk.ChunkIndex}.");
            }
        }

        var documentId = Guid.NewGuid();

        var documentRecord = new DocumentRecord
        {
            Id = documentId,
            FileName = Path.GetFileName(document.FileName),
            FileExtension = Path.GetExtension(document.FileName),
            TotalChunks = document.Chunks.Count,
            EmbeddingDimensions = document.EmbeddingDimensions,
            EmbeddingModel = embeddingModel,
            CreatedAtUtc = DateTime.UtcNow,

            Chunks = document.Chunks.Select(chunk =>
                new DocumentChunkRecord
                {
                    Id = Guid.NewGuid(),
                    DocumentId = documentId,
                    ChunkIndex = chunk.ChunkIndex,
                    PageNumber = chunk.PageNumber,
                    Content = chunk.Content,
                    Embedding = new Vector(chunk.Embedding)
                }).ToList()
        };

        _context.DocumentRecords.Add(documentRecord);

        // A single SaveChanges call is transactional in EF Core
        // when the provider supports transactions.
        await _context.SaveChangesAsync(cancellationToken);

        return documentId;
    }
}