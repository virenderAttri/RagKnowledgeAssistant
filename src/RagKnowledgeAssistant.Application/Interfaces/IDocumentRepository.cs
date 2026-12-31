using RagKnowledgeAssistant.Application.DTOs;

namespace RagKnowledgeAssistant.Application.Interfaces;

public interface IDocumentRepository
{
    Task<Guid> SaveAsync(
        ProcessedDocument document,
        string embeddingModel,
        CancellationToken cancellationToken = default);
}