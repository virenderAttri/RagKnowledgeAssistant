using Microsoft.EntityFrameworkCore;
using RagKnowledgeAssistant.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RagKnowledgeAssistant.Infrastructure.Persistence
{
    public class RagKnowledgeDbContext(DbContextOptions<RagKnowledgeDbContext> options) : DbContext(options)
    {
        public DbSet<DocumentRecord> DocumentRecords { get; set; }
        public DbSet<DocumentChunkRecord> DocumentChunkRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasPostgresExtension("vector");
            modelBuilder.Entity<DocumentRecord>(entity =>
            {
                entity.ToTable("Documents");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.FileName)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(x => x.FileExtension)
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(x => x.EmbeddingModel)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.CreatedAtUtc)
                    .HasColumnType("timestamp with time zone");

                entity.HasMany(x => x.Chunks)
                    .WithOne(x => x.Document)
                    .HasForeignKey(x => x.DocumentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DocumentChunkRecord>(entity =>
            {
                entity.ToTable("DocumentChunks");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Content)
                    .HasColumnType("text")
                    .IsRequired();

                entity.Property(x => x.Embedding)
                    .HasColumnType("vector(768)")
                    .IsRequired();

                entity.HasIndex(x => new
                {
                    x.DocumentId,
                    x.ChunkIndex
                }).IsUnique();
            });
        }
    }
}
