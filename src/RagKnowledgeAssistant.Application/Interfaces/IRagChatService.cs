using RagKnowledgeAssistant.Application.DTOs;

namespace RagKnowledgeAssistant.Application.Interfaces;

public interface IRagChatService
{
    Task<RagChatResponse> ChatAsync(
        RagChatRequest request,
        CancellationToken cancellationToken = default);
}