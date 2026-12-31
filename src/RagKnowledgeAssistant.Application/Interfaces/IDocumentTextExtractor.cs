using RagKnowledgeAssistant.Application.DTOs;

namespace RagKnowledgeAssistant.Application.Interfaces;

public interface IDocumentTextExtractor
{
    Task<List<ExtractedPage>> ExtractAsync(
        Stream fileStream,
        string fileExtension,
        CancellationToken cancellationToken = default);
}