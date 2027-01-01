# RAG Knowledge Assistant

A .NET 8 Web API that answers questions from your own documents using Retrieval-Augmented Generation (RAG). Models run locally through Ollama.

## Features

- Upload PDF, DOCX or TXT files (up to 10 MB)
- Text extraction and chunking (1,000 characters with 150 overlap)
- Embeddings with `nomic-embed-text`, stored in PostgreSQL with pgvector
- Semantic search over document chunks
- Answers from `llama3.2` based on the retrieved context, returned with their sources

## How it works

```
Upload:   file -> extract text -> chunk -> embed -> PostgreSQL (pgvector)
Question: query -> embed -> retrieve top chunks -> LLM -> answer + sources
```

## Tech stack

C#, .NET 8, ASP.NET Core Web API, Entity Framework Core, PostgreSQL 16 with pgvector, Docker, Ollama, Swagger

## Project structure (Clean Architecture)

| Project (under `src/`) | Responsibility |
|---|---|
| `RagKnowledgeAssistant.API` | Controllers and startup |
| `RagKnowledgeAssistant.Application` | Interfaces, DTOs, RAG and search services |
| `RagKnowledgeAssistant.Domain` | Entities |
| `RagKnowledgeAssistant.Infrastructure` | Database, Ollama clients, document processing |

## Getting started

### Prerequisites

- .NET 8 SDK
- Docker Desktop
- [Ollama](https://ollama.com)

### Setup

```bash
git clone https://github.com/virenderAttri/RagKnowledgeAssistant.git
cd RagKnowledgeAssistant

# 1. Set your own local database password
# Create a file named .env in the root folder with this line:
#   POSTGRES_PASSWORD=YourLocalPassword
dotnet user-secrets set "ConnectionStrings:RagKnowledgeDb" "Host=localhost;Port=5432;Database=RagKnowledgeDb;Username=ragadmin;Password=YourLocalPassword" --project src/RagKnowledgeAssistant.API

# Start PostgreSQL with pgvector
docker compose up -d

# 2. Download the models
ollama pull llama3.2
ollama pull nomic-embed-text

# 3. Create the database tables
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update --project src/RagKnowledgeAssistant.Infrastructure --startup-project src/RagKnowledgeAssistant.API

# 4. Run the API
dotnet run --project src/RagKnowledgeAssistant.API --launch-profile http
```

Open Swagger at `http://localhost:5154/swagger`.

Ollama settings are in `src/RagKnowledgeAssistant.API/appsettings.json`. The database connection string is kept in .NET user secrets and the Docker password in a local `.env` file, so neither is committed.

## API

### Upload a document

`POST /api/Documents/upload` (multipart form, field name `file`)

```bash
curl -F "file=@sample.pdf" http://localhost:5154/api/Documents/upload
```

### Ask a question

`POST /api/RagChat`

```json
{
  "query": "What is this document about?",
  "topK": 5
}
```

The response contains `answer` and `sources` (file name, page number, chunk and similarity score). `topK` can be 1 to 20.

### Search only

`POST /api/Search` takes the same body and returns the matching chunks without calling the chat model.

## Roadmap

- Improve retrieval, including vector indexing
- Move from PostgreSQL to SQL Server 2025