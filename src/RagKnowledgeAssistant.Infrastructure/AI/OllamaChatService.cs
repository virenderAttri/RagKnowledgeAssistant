using System.Net.Http.Json;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Infrastructure.Configuration;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace RagKnowledgeAssistant.Infrastructure.AI;

public sealed class OllamaChatService(
    IHttpClientFactory httpClientFactory,
    IOptions<OllamaSettings> options,
    ILogger<OllamaChatService> logger) : IChatService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly OllamaSettings _settings = options.Value;
    private readonly ILogger<OllamaChatService> _logger = logger;

    public async Task<ChatResponse> GenerateAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Prompt);

        var client = _httpClientFactory.CreateClient("Ollama");

        var messages = new List<object>();

        if (!string.IsNullOrWhiteSpace(request.SystemPrompt))
        {
            messages.Add(new
            {
                role = "system",
                content = request.SystemPrompt
            });
        }

        messages.Add(new
        {
            role = "user",
            content = request.Prompt
        });

        var payload = new
        {
            model = _settings.ChatModel,
            messages,
            stream = false,
            options = new
            {
                temperature = request.Temperature,
                num_predict = request.MaxTokens
            }
        };

        _logger.LogInformation(
            "Sending chat request to Ollama. Model: {Model}",
            _settings.ChatModel);

        using var response = await client.PostAsJsonAsync(
            "/api/chat",
            payload,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync(
                cancellationToken);

            _logger.LogError(
                "Ollama chat failed. Status: {Status}. Error: {Error}",
                response.StatusCode,
                error);

            throw new HttpRequestException(
                $"Ollama chat failed: {error}",
                null,
                response.StatusCode);
        }

        var result = await response.Content
            .ReadFromJsonAsync<OllamaChatApiResponse>(
                cancellationToken: cancellationToken);

        var content = result?.Message?.Content;

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidOperationException(
                "Ollama returned an empty chat response.");
        }

        return new ChatResponse
        {
            Model = result?.Model ?? _settings.ChatModel,
            Content = content
        };
    }

    private sealed class OllamaChatApiResponse
    {
        public string? Model { get; set; }

        public OllamaChatMessage? Message { get; set; }
    }

    private sealed class OllamaChatMessage
    {
        public string? Role { get; set; }

        public string? Content { get; set; }
    }
}