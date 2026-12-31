using Microsoft.Extensions.DependencyInjection;
using RagKnowledgeAssistant.Application.Interfaces;
using RagKnowledgeAssistant.Application.Services;
using System.Runtime.CompilerServices;

namespace RagKnowledgeAssistant.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplications(this IServiceCollection services)
    {
        services.AddScoped<IRagChatService, RagChatService>();
        return services;
    }
}
