using RagKnowledgeAssistant.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Application.Interfaces
{
    public interface IEmbeddingService
    {
        Task<EmbeddingResponse> GenerateAsync(
            string text,
            CancellationToken cancellationToken = default);

        Task<List<EmbeddingResponse>> GenerateBatchAsync(
            List<string> texts,
            CancellationToken cancellationToken = default);
    }
}
