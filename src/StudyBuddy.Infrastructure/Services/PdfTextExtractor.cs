using StudyBuddy.Application.Common.Interfaces;
using System.Text;
using UglyToad.PdfPig;

namespace StudyBuddy.Infrastructure.Services;

public sealed class PdfTextExtractor : IPdfTextExtractor
{
    public Task<string> ExtractTextAsync(Stream pdfStream, CancellationToken cancellationToken = default)
    {
        var sb = new StringBuilder();
        using var document = PdfDocument.Open(pdfStream);
        foreach (var page in document.GetPages())
        {
            foreach (var word in page.GetWords())
            {
                sb.Append(word.Text);
                sb.Append(' ');
            }
            sb.AppendLine();
        }
        return Task.FromResult(sb.ToString());
    }
}
