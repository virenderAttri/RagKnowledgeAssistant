using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Application.DTOs
{
    public sealed class EmbeddingResponse
    {
        public float[] Vector { get; set; } = [];

        public int Dimensions { get; set; }
    }
}
