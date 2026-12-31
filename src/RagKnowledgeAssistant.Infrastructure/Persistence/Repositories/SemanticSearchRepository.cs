using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Infrastructure.Persistence;

namespace RagKnowledgeAssistant.Infrastructure.Persistence.Repositories;

public sealed class SemanticSearchRepository : IVectorSearchRepository
{
    private readonly RagKnowledgeDbContext _context;

    public SemanticSearchRepository(RagKnowledgeDbContext context)
    {
        _context = context;
    }

    public async Task<List<SearchResult>> SearchAsync(
        float[] queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default)
    {
        if (queryEmbedding == null || queryEmbedding.Length == 0)
            throw new ArgumentException("Query embedding cannot be empty.");

        if (topK < 1 || topK > 20)
            throw new ArgumentException("TopK must be between 1 and 20.");

        var vector = new Vector(queryEmbedding);

        var results = await _context.DocumentChunkRecords
            .AsNoTracking()
            .OrderBy(x => x.Embedding.CosineDistance(vector))
            .Take(topK)
            .Select(x => new SearchResult
            {
                DocumentId = x.DocumentId,
                FileName = x.Document.FileName,
                ChunkId = x.Id,
                ChunkIndex = x.ChunkIndex,
                PageNumber = x.PageNumber,
                Content = x.Content,
                SimilarityScore =
                    1.0 - x.Embedding.CosineDistance(vector)
            })
            .ToListAsync(cancellationToken);

        return results;
    }
}