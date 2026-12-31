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
        var results = await GenerateBatchAsync(
            [text],
            cancellationToken);

        return results[0];
    }

    public async Task<List<EmbeddingResponse>> GenerateBatchAsync(
        List<string> texts,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(texts);

        if (texts.Count == 0)
            return [];

        if (texts.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException(
                "Input texts cannot contain null or empty values.",
                nameof(texts));

        var client = _httpClientFactory.CreateClient("Ollama");

        var request = new
        {
            model = _settings.EmbeddingModel,
            input = texts
        };

        using var response = await client.PostAsJsonAsync(
            "/api/embed",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<
            OllamaEmbeddingApiResponse>(
                cancellationToken: cancellationToken);

        if (result?.Embeddings == null)
            throw new InvalidOperationException(
                "Ollama returned an empty embedding response.");

        var dimensions = result.Embeddings[0].Length;

        if (dimensions == 0 ||
            result.Embeddings.Any(e => e.Length != dimensions))
        {
            throw new InvalidOperationException(
                "Ollama returned embeddings with invalid dimensions.");
        }

        return result.Embeddings
            .Select(e => new EmbeddingResponse
            {
                Vector = e,
                Dimensions = dimensions
            })
            .ToList();
    }

    private sealed class OllamaEmbeddingApiResponse
    {
        public float[][]? Embeddings { get; set; }
    }
}