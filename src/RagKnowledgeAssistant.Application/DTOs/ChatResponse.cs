using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Application.DTOs
{
    public sealed class ChatResponse
    {
        public string Model { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
}
