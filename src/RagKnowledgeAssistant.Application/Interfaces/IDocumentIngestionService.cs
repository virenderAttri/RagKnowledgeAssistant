using RagKnowledgeAssistant.Application.DTOs;

namespace RagKnowledgeAssistant.Application.Interfaces;

public interface IDocumentIngestionService
{
    Task<ProcessedDocument> ProcessAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default);
}