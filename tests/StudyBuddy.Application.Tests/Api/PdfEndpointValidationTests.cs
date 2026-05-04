using System.Net;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudyBuddy.Infrastructure.Persistence;

namespace StudyBuddy.Application.Tests.Api;

public class PdfEndpointValidationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PdfEndpointValidationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                var dbDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (dbDescriptor != null) services.Remove(dbDescriptor);
                services.AddDbContext<AppDbContext>(opt =>
                    opt.UseInMemoryDatabase("pdf-endpoint-test-" + Guid.NewGuid()));
            }))
            .CreateClient();
    }

    [Fact]
    public async Task PdfUpload_NullContentType_WithPdfFilename_PassesValidationReturnsNotFound()
    {
        // Null ContentType + .pdf filename now passes validation; fails at course lookup
        var courseId = Guid.NewGuid();
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([0x25, 0x50, 0x44, 0x46]);
        form.Add(fileContent, "file", "test.pdf");

        var response = await _client.PostAsync($"/api/courses/{courseId}/materials/pdf", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("NOT_FOUND");
        body.Should().NotContain("VALIDATION");
    }

    [Fact]
    public async Task PdfUpload_OctetStreamWithPdfFilename_PassesValidationReturnsNotFound()
    {
        // application/octet-stream + .pdf filename accepted; fails at course lookup
        var courseId = Guid.NewGuid();
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([0x25, 0x50, 0x44, 0x46]);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        form.Add(fileContent, "file", "document.pdf");

        var response = await _client.PostAsync($"/api/courses/{courseId}/materials/pdf", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("NOT_FOUND");
        body.Should().NotContain("VALIDATION");
    }

    [Fact]
    public async Task PdfUpload_WrongContentTypeAndWrongExtension_Returns400Validation()
    {
        // image/png + .png filename → rejected (neither valid content-type nor .pdf extension)
        var courseId = Guid.NewGuid();
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([0x89, 0x50, 0x4E, 0x47]);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", "image.png");

        var response = await _client.PostAsync($"/api/courses/{courseId}/materials/pdf", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("VALIDATION");
    }

    [Fact]
    public async Task PdfUpload_FileTooLarge_Returns400PdfTooLarge()
    {
        var courseId = Guid.NewGuid();
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(new byte[11 * 1024 * 1024]);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
        form.Add(fileContent, "file", "big.pdf");

        var response = await _client.PostAsync($"/api/courses/{courseId}/materials/pdf", form);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("PDF_TOO_LARGE");
    }
}
