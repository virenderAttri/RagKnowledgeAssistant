using RagKnowledgeAssistant.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Application.Interfaces
{
    public interface IChatService
    {
        Task<ChatResponse> GenerateAsync(
            ChatRequest request,
            CancellationToken cancellationToken = default);
    }
}
