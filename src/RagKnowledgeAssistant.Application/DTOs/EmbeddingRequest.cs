using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Application.DTOs
{
    public sealed class EmbeddingRequest
    {
        [Required]
        [MinLength(1)]
        public string Text { get; set; } = string.Empty;
    }
}
