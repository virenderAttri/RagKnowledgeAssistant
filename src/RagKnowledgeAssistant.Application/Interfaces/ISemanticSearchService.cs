using RagKnowledgeAssistant.Application.DTOs;

namespace RagKnowledgeAssistant.Application.Interfaces;

public interface ISemanticSearchService
{
    Task<List<SearchResult>> SearchAsync(
        SearchRequest request,
        CancellationToken cancellationToken = default);
}