using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Application.DTOs
{
    public sealed class ChatRequest
    {
        [Required]
        [MinLength(1)]
        public string Prompt { get; set; } = string.Empty;

        public string? SystemPrompt { get; set; }

        [Range(0.0, 2.0)]
        public double Temperature { get; set; } = 0.7;

        [Range(1, 8192)]
        public int MaxTokens { get; set; } = 1024;
    }
}
