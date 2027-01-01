using Microsoft.Extensions.Options;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Application.Settings;

namespace RagKnowledgeAssistant.Application.Services;

public sealed class SemanticSearchService(
    IEmbeddingService embeddingService,
    IVectorSearchRepository vectorSearchRepository,
    IOptions<RagSettings> ragOptions) : ISemanticSearchService
{
    private readonly IEmbeddingService _embeddingService = embeddingService;
    private readonly IVectorSearchRepository _vectorSearchRepository = vectorSearchRepository;

    private readonly RagSettings _ragSettings = ragOptions.Value;

    public async Task<List<SearchResult>> SearchAsync(
        SearchRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            throw new ArgumentException("Search query cannot be empty.");

        if (request.TopK < 1 || request.TopK > 20)
            throw new ArgumentException("TopK must be between 1 and 20.");

        var embeddingResponse = await _embeddingService.GenerateAsync(
            request.Query,
            cancellationToken);

        if (embeddingResponse.Vector.Length != 768)
        {
            throw new InvalidOperationException(
                "Query embedding dimensions do not match stored document embeddings.");
        }

        var results = await _vectorSearchRepository.SearchAsync(embeddingResponse.Vector, request.TopK,
    cancellationToken);

        return results
            .Where(x => x.SimilarityScore >=
                        _ragSettings.MinimumSimilarityScore)
            .ToList();
    }
}