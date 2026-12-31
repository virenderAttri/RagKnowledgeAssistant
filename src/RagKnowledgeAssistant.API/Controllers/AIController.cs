using Microsoft.AspNetCore.Mvc;

using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Infrastructure.DocumentProcessing;

namespace RagKnowledgeAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIController(
    IChatService chatService,
    IEmbeddingService embeddingService,
    ITextChunkingService textChunkingService) : ControllerBase
{
    private readonly IChatService _chatService = chatService;
    private readonly IEmbeddingService _embeddingService = embeddingService;
    private readonly ITextChunkingService _textChunkingService = textChunkingService;

    [HttpPost("chat")]
    [ProducesResponseType(typeof(ChatResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ChatResponse>> Chat(
        [FromBody] ChatRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _chatService.GenerateAsync(
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("embeddings")]
    [ProducesResponseType(typeof(EmbeddingResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<EmbeddingResponse>> GenerateEmbedding(
        [FromBody] EmbeddingRequest request,
        CancellationToken cancellationToken)
    {
        var texts = new List<string>
                    {
                        "ASP.NET Core is a web development framework.",
                        "Entity Framework Core is an ORM for .NET.",
                        "PostgreSQL supports vector similarity search."
                    };

        var embeddings = await _embeddingService.GenerateBatchAsync(texts);
        //var result = await _embeddingService.GenerateAsync(
        //    request.Text,
        //    cancellationToken);

        return Ok(embeddings);
    }

    [HttpPost("chunking")]
    [ProducesResponseType(typeof(List<DocumentChunk>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DocumentChunk>>> CreateChunks(CancellationToken cancellationToken)
    {
        var chunkingService = new TextChunkingService();

        var pages = new List<ExtractedPage>
                    {
                        new()
                        {
                            PageNumber = 1,
                            Content = new string('A', 2500)
                        }
                    };
        var chunks = chunkingService.CreateChunks(pages, chunkSize: 1000, overlap: 150);

        return Ok(chunks);
    }
}