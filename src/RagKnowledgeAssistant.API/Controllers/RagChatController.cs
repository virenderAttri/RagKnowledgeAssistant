using Microsoft.AspNetCore.Mvc;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;

namespace RagKnowledgeAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RagChatController(IRagChatService ragChatService) : ControllerBase
{
    private readonly IRagChatService _ragChatService = ragChatService;

    [HttpPost]
    public async Task<IActionResult> Chat(
        [FromBody] RagChatRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _ragChatService.ChatAsync(
                request,
                cancellationToken);

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}