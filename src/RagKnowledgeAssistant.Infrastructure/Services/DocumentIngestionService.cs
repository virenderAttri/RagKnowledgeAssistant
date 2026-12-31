using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;

namespace RagKnowledgeAssistant.Infrastructure.Services;

public sealed class DocumentIngestionService(
    IDocumentTextExtractor textExtractor,
    ITextChunkingService chunkingService,
    IEmbeddingService embeddingService) : IDocumentIngestionService
{
    private readonly IDocumentTextExtractor _textExtractor = textExtractor;
    private readonly ITextChunkingService _chunkingService = chunkingService;
    private readonly IEmbeddingService _embeddingService = embeddingService;

    public async Task<ProcessedDocument> ProcessAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate input
        if (fileStream == null || !fileStream.CanRead)
            throw new ArgumentException("Invalid file stream.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.");

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var allowedExtensions = new[] { ".pdf", ".docx", ".txt" };

        if (!allowedExtensions.Contains(extension))
            throw new NotSupportedException(
                $"File type '{extension}' is not supported.");

        cancellationToken.ThrowIfCancellationRequested();

        // 2. Extract document text
        var pages = await _textExtractor.ExtractAsync(
            fileStream,
            extension,
            cancellationToken);

        if (pages == null || pages.Count == 0)
            throw new InvalidOperationException(
                "No readable content found in document.");

        // 3. Create text chunks
        var chunks = _chunkingService.CreateChunks(pages);

        if (chunks.Count == 0)
            throw new InvalidOperationException(
                "Unable to create document chunks.");

        // 4. Generate embeddings in batch
        var texts = chunks
            .Select(x => x.Content)
            .ToList();

        var embeddings = await _embeddingService.GenerateBatchAsync(
            texts,
            cancellationToken);

        // 5. Validate embeddings
        if (embeddings == null || embeddings.Count != chunks.Count)
            throw new InvalidOperationException(
                "Embedding count does not match chunk count.");

        var dimensions = embeddings[0].Dimensions;

        if (dimensions <= 0)
            throw new InvalidOperationException(
                "Invalid embedding dimensions.");

        for (int i = 0; i < chunks.Count; i++)
        {
            var embedding = embeddings[i];

            if (embedding.Vector == null ||
                embedding.Vector.Length != dimensions ||
                embedding.Dimensions != dimensions)
            {
                throw new InvalidOperationException(
                    $"Invalid embedding at chunk index {i}.");
            }

            // 6. Attach embedding to corresponding chunk
            chunks[i].Embedding = embedding.Vector;
        }

        // 7. Return processed document
        return new ProcessedDocument
        {
            FileName = Path.GetFileName(fileName),
            TotalChunks = chunks.Count,
            EmbeddingDimensions = dimensions,
            Chunks = chunks
        };
    }
}