using Microsoft.AspNetCore.Mvc;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;

namespace RagKnowledgeAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController(
    ISemanticSearchService semanticSearchService) : ControllerBase
{
    private readonly ISemanticSearchService _semanticSearchService = semanticSearchService;

    [HttpPost]
    public async Task<IActionResult> Search(
        [FromBody] SearchRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var results = await _semanticSearchService.SearchAsync(
                request,
                cancellationToken);

            return Ok(results);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}