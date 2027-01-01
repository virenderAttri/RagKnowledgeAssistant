using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Application.Services;
using RagKnowledgeAssistant.Application.Settings;
using RagKnowledgeAssistant.Infrastructure.AI;
using RagKnowledgeAssistant.Infrastructure.Configuration;
using RagKnowledgeAssistant.Infrastructure.DocumentProcessing;
using RagKnowledgeAssistant.Infrastructure.Persistence;
using RagKnowledgeAssistant.Infrastructure.Persistence.Repositories;
using RagKnowledgeAssistant.Infrastructure.Services;

namespace RagKnowledgeAssistant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<OllamaSettings>()
            .Bind(configuration.GetSection(OllamaSettings.SectionName))
            .Validate(
                settings =>
                    Uri.TryCreate(
                        settings.BaseUrl,
                        UriKind.Absolute,
                        out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp ||
                     uri.Scheme == Uri.UriSchemeHttps),
                "Ollama BaseUrl must be a valid HTTP or HTTPS URL.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.ChatModel),
                "ChatModel is required.")
            .Validate(
                settings => !string.IsNullOrWhiteSpace(settings.EmbeddingModel),
                "EmbeddingModel is required.")
            .Validate(
                settings => settings.TimeoutSeconds > 0,
                "TimeoutSeconds must be greater than zero.")
            .ValidateOnStart();

        services.AddHttpClient("Ollama", (serviceProvider, client) =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptions<OllamaSettings>>()
                .Value;

            client.BaseAddress = new Uri(settings.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(
                settings.TimeoutSeconds);
        });

        services.AddDbContext<RagKnowledgeDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("RagKnowledgeDb"),
                npgsqlOptions =>
                {
                    npgsqlOptions.UseVector();
                });
        });

        services.Configure<RagSettings>(
    configuration.GetSection("RagSettings"));

        services.AddScoped<IChatService, OllamaChatService>();

        services.AddScoped<IEmbeddingService, OllamaEmbeddingService>();

        services.AddScoped<IDocumentTextExtractor, DocumentTextExtractor>();

        services.AddScoped<ITextChunkingService, TextChunkingService>();

        services.AddScoped<IDocumentIngestionService, DocumentIngestionService>();

        services.AddScoped<IDocumentRepository, DocumentRepository>();

        services.AddScoped<IVectorSearchRepository, SemanticSearchRepository>();

        services.AddScoped<ISemanticSearchService, SemanticSearchService>();

        return services;
    }
}