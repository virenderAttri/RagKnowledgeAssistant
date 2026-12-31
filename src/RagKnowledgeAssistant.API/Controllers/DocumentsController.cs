using Microsoft.AspNetCore.Mvc;
using RagKnowledgeAssistant.Application.Interfaces;

namespace RagKnowledgeAssistant.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController(
    IDocumentIngestionService ingestionService,
    IDocumentRepository documentRepository,
    IConfiguration configuration,
    ILogger<DocumentsController> logger) : ControllerBase
{
    private readonly IDocumentIngestionService _ingestionService = ingestionService;
    private readonly ILogger<DocumentsController> _logger = logger;

    private readonly IDocumentRepository _documentRepository = documentRepository;

    private readonly IConfiguration _configuration = configuration;

    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".docx",
            ".txt"
        };

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxFileSize)]
    public async Task<IActionResult> Upload(
     IFormFile file,
     CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "Please select a valid document."
            });
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest(new
            {
                message = "File size cannot exceed 10 MB."
            });
        }

        var extension = Path.GetExtension(file.FileName);

        if (!AllowedExtensions.Contains(extension))
        {
            return BadRequest(new
            {
                message = "Only PDF, DOCX and TXT files are supported."
            });
        }

        try
        {
            // 1. Get embedding model from configuration
            var embeddingModel =
                _configuration["Ollama:EmbeddingModel"];

            if (string.IsNullOrWhiteSpace(embeddingModel))
            {
                throw new InvalidOperationException(
                    "Embedding model is not configured.");
            }

            // 2. Process document: extract, chunk and generate embeddings
            await using var stream = file.OpenReadStream();

            var processedDocument = await _ingestionService.ProcessAsync(
                stream,
                Path.GetFileName(file.FileName),
                cancellationToken);

            // 3. Save document and chunks to PostgreSQL
            var documentId = await _documentRepository.SaveAsync(
                processedDocument,
                embeddingModel,
                cancellationToken);

            // 4. Return response
            return Ok(new
            {
                message = "Document uploaded and saved successfully.",
                documentId,
                fileName = processedDocument.FileName,
                totalChunks = processedDocument.TotalChunks,
                embeddingDimensions = processedDocument.EmbeddingDimensions,
                embeddingModel
            });
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Document processing failed.");

            return BadRequest(new { message = ex.Message });
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            return StatusCode(499, new
            {
                message = "Document processing was cancelled."
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Document upload or persistence failed.");

            return StatusCode(500, new
            {
                message = "An error occurred while processing or saving the document."
            });
        }
    }
}