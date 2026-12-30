using Microsoft.AspNetCore.Mvc;

using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;

namespace RagKnowledgeAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIController(
    IChatService chatService,
    IEmbeddingService embeddingService) : ControllerBase
{
    private readonly IChatService _chatService = chatService;
    private readonly IEmbeddingService _embeddingService = embeddingService;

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
        var result = await _embeddingService.GenerateAsync(
            request.Text,
            cancellationToken);

        return Ok(result);
    }
}