public sealed class SearchResult
{
    public Guid DocumentId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public Guid ChunkId { get; set; }

    public int ChunkIndex { get; set; }

    public int? PageNumber { get; set; }

    public string Content { get; set; } = string.Empty;

    public double SimilarityScore { get; set; }
}