using RagKnowledgeAssistant.Application.DTOs;

namespace RagKnowledgeAssistant.Application.Interfaces;

public interface ITextChunkingService
{
    List<DocumentChunk> CreateChunks(
        List<ExtractedPage> pages,
        int chunkSize = 1000,
        int overlap = 150);
}