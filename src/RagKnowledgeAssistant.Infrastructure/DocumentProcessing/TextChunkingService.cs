
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;

namespace RagKnowledgeAssistant.Infrastructure.DocumentProcessing;

public sealed class TextChunkingService : ITextChunkingService
{
    public List<DocumentChunk> CreateChunks(
        List<ExtractedPage> pages,
        int chunkSize = 1000,
        int overlap = 150)
    {
        ArgumentNullException.ThrowIfNull(pages);

        if (chunkSize <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(chunkSize),
                "Chunk size must be greater than zero.");

        if (overlap < 0 || overlap >= chunkSize)
            throw new ArgumentOutOfRangeException(
                nameof(overlap),
                "Overlap must be non-negative and smaller than chunk size.");

        var chunks = new List<DocumentChunk>();
        var chunkIndex = 0;

        foreach (var page in pages)
        {
            if (string.IsNullOrWhiteSpace(page.Content))
                continue;

            var content = page.Content.Trim();
            var start = 0;

            while (start < content.Length)
            {
                var remaining = content.Length - start;

                if (remaining <= chunkSize)
                {
                    AddChunk(
                        chunks,
                        chunkIndex++,
                        page.PageNumber,
                        content[start..].Trim());

                    break;
                }

                var end = start + chunkSize;

                // Prefer splitting at a word boundary.
                var lastSpace = content.LastIndexOf(
                    ' ', end - 1, chunkSize);

                if (lastSpace > start)
                    end = lastSpace;

                var chunkText = content[start..end].Trim();

                if (!string.IsNullOrWhiteSpace(chunkText))
                {
                    AddChunk(
                        chunks,
                        chunkIndex++,
                        page.PageNumber,
                        chunkText);
                }

                // Move forward while retaining overlap.
                var nextStart = end - overlap;

                // Ensure progress and avoid splitting at the same position.
                start = Math.Max(start + 1, nextStart);

                // Skip leading whitespace.
                while (start < content.Length &&
                       char.IsWhiteSpace(content[start]))
                {
                    start++;
                }
            }
        }

        return chunks;
    }

    private static void AddChunk(
        List<DocumentChunk> chunks,
        int index,
        int? pageNumber,
        string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return;

        chunks.Add(new DocumentChunk
        {
            ChunkIndex = index,
            PageNumber = pageNumber,
            Content = content,
            Embedding = []
        });
    }
}
