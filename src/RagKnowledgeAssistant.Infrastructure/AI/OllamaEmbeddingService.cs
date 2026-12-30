using System.Net.Http.Json;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Infrastructure.Configuration;

namespace RagKnowledgeAssistant.Infrastructure.AI;

public sealed class OllamaEmbeddingService(
    IHttpClientFactory httpClientFactory,
    IOptions<OllamaSettings> options,
    ILogger<OllamaEmbeddingService> logger) : IEmbeddingService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly OllamaSettings _settings = options.Value;
    private readonly ILogger<OllamaEmbeddingService> _logger = logger;

    public async Task<EmbeddingResponse> GenerateAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var client = _httpClientFactory.CreateClient("Ollama");

        var payload = new
        {
            model = _settings.EmbeddingModel,
            input = text
        };

        _logger.LogInformation(
            "Generating embedding using model: {Model}",
            _settings.EmbeddingModel);

        using var response = await client.PostAsJsonAsync(
            "/api/embed",
            payload,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(
                cancellationToken);

            _logger.LogError(
                "Ollama embedding failed. Status: {Status}. Error: {Error}",
                response.StatusCode,
                error);

            throw new HttpRequestException(
                $"Ollama embedding failed: {error}",
                null,
                response.StatusCode);
        }

        var result = await response.Content
            .ReadFromJsonAsync<OllamaEmbeddingApiResponse>(
                cancellationToken: cancellationToken);

        var vector = result?.Embeddings?.FirstOrDefault();

        if (vector is null || vector.Length == 0)
        {
            throw new InvalidOperationException(
                "Ollama returned an empty embedding.");
        }

        return new EmbeddingResponse
        {
            Vector = vector,
            Dimensions = vector.Length
        };
    }

    private sealed class OllamaEmbeddingApiResponse
    {
        public float[][]? Embeddings { get; set; }
    }
}