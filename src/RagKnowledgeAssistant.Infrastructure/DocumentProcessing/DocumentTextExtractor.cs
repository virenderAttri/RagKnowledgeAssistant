
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using RagKnowledgeAssistant.Application.DTOs;
using RagKnowledgeAssistant.Application.Interfaces;
using UglyToad.PdfPig;

namespace RagKnowledgeAssistant.Infrastructure.DocumentProcessing;

public sealed class DocumentTextExtractor : IDocumentTextExtractor
{
    public async Task<List<ExtractedPage>> ExtractAsync(
        Stream fileStream,
        string fileExtension,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fileStream);

        if (!fileStream.CanRead)
            throw new ArgumentException("File stream is not readable.");

        if (fileStream.CanSeek)
            fileStream.Position = 0;

        var extension = fileExtension.Trim().ToLowerInvariant();

        var pages = extension switch
        {
            ".pdf" => ExtractPdf(fileStream, cancellationToken),
            ".docx" => ExtractDocx(fileStream, cancellationToken),
            ".txt" => await ExtractTxtAsync(fileStream, cancellationToken),
            _ => throw new NotSupportedException(
                $"File format '{extension}' is not supported.")
        };

        if (pages.Count == 0 ||
            pages.All(p => string.IsNullOrWhiteSpace(p.Content)))
        {
            throw new InvalidOperationException(
                "No readable text was found in the uploaded document.");
        }

        return pages;
    }

    private static List<ExtractedPage> ExtractPdf(
        Stream stream,
        CancellationToken cancellationToken)
    {
        var result = new List<ExtractedPage>();

        using var document = PdfDocument.Open(stream);

        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            result.Add(new ExtractedPage
            {
                PageNumber = page.Number,
                Content = page.Text
            });
        }

        return result;
    }

    private static List<ExtractedPage> ExtractDocx(
        Stream stream,
        CancellationToken cancellationToken)
    {
        var result = new List<ExtractedPage>();

        using var document = WordprocessingDocument.Open(
            stream, false);

        var body = document.MainDocumentPart?.Document?.Body;

        if (body == null)
            return result;

        var paragraphs = body.Descendants<Paragraph>();

        var content = new List<string>();

        foreach (var paragraph in paragraphs)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var text = paragraph.InnerText;

            if (!string.IsNullOrWhiteSpace(text))
                content.Add(text);
        }

        if (content.Count > 0)
        {
            result.Add(new ExtractedPage
            {
                PageNumber = null,
                Content = string.Join(
                    Environment.NewLine, content)
            });
        }

        return result;
    }

    private static async Task<List<ExtractedPage>> ExtractTxtAsync(
        Stream stream,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(
            stream,
            System.Text.Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 4096,
            leaveOpen: true);

        var content = await reader.ReadToEndAsync(
            cancellationToken);

        return string.IsNullOrWhiteSpace(content)
            ? []
            :
            [
                new ExtractedPage
                {
                    PageNumber = null,
                    Content = content
                }
            ];
    }
}
