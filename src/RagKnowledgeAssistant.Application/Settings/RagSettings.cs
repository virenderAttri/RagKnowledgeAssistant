namespace RagKnowledgeAssistant.Application.Settings;

public sealed class RagSettings
{
    public int DefaultTopK { get; set; } = 5;

    public int MaxTopK { get; set; } = 20;

    public double MinimumSimilarityScore { get; set; } = 0.40;
}