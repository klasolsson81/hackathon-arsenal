using System.Text;
using System.Text.Json;
using StudyBuddy.Application.Common.Interfaces;

namespace StudyBuddy.Infrastructure.Services;

public class GithubContentFetcher(HttpClient httpClient) : IGithubContentFetcher
{
    private const string ApiBase = "https://api.github.com";

    public async Task<string> FetchContentAsync(string repoUrl, CancellationToken cancellationToken = default)
    {
        var (owner, repo) = ParseRepoUrl(repoUrl);
        var sb = new StringBuilder();

        var readme = await FetchReadmeAsync(owner, repo, cancellationToken);
        if (readme is not null)
        {
            sb.AppendLine($"# README — {owner}/{repo}");
            sb.AppendLine(readme);
        }

        var mdFiles = await FetchRootMdFilesAsync(owner, repo, cancellationToken);
        foreach (var (name, text) in mdFiles)
        {
            if (sb.Length > 0) sb.AppendLine("\n---\n");
            sb.AppendLine($"# {name}");
            sb.AppendLine(text);
        }

        return sb.ToString().Trim();
    }

    private async Task<string?> FetchReadmeAsync(string owner, string repo, CancellationToken ct)
    {
        try
        {
            using var req = BuildRequest($"{ApiBase}/repos/{owner}/{repo}/readme");
            var response = await httpClient.SendAsync(req, ct);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            var encoded = doc.RootElement.GetProperty("content").GetString() ?? "";
            return DecodeBase64(encoded);
        }
        catch
        {
            return null;
        }
    }

    private async Task<List<(string Name, string Content)>> FetchRootMdFilesAsync(string owner, string repo, CancellationToken ct)
    {
        var results = new List<(string, string)>();
        try
        {
            using var req = BuildRequest($"{ApiBase}/repos/{owner}/{repo}/contents");
            var response = await httpClient.SendAsync(req, ct);
            if (!response.IsSuccessStatusCode) return results;

            var json = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);

            var fetchTasks = doc.RootElement.EnumerateArray()
                .Where(e =>
                    e.GetProperty("type").GetString() == "file" &&
                    e.GetProperty("name").GetString() is { } n &&
                    n.EndsWith(".md", StringComparison.OrdinalIgnoreCase) &&
                    !n.Equals("README.md", StringComparison.OrdinalIgnoreCase))
                .Select(e => (
                    Name: e.GetProperty("name").GetString()!,
                    DownloadUrl: e.GetProperty("download_url").GetString()))
                .Where(x => x.DownloadUrl is not null)
                .ToList();

            foreach (var (name, downloadUrl) in fetchTasks)
            {
                try
                {
                    using var fileReq = BuildRequest(downloadUrl!);
                    var fileResponse = await httpClient.SendAsync(fileReq, ct);
                    if (!fileResponse.IsSuccessStatusCode) continue;
                    var text = await fileResponse.Content.ReadAsStringAsync(ct);
                    results.Add((name, text));
                }
                catch { /* skip unreadable files */ }
            }
        }
        catch { /* if listing fails, return what we have */ }

        return results;
    }

    private static HttpRequestMessage BuildRequest(string url)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Add("User-Agent", "StudyBuddy/1.0");
        req.Headers.Add("Accept", "application/vnd.github+json");
        return req;
    }

    private static (string Owner, string Repo) ParseRepoUrl(string url)
    {
        var uri = new Uri(url.Trim());
        var parts = uri.AbsolutePath.Trim('/').Split('/');
        if (parts.Length < 2)
            throw new ArgumentException($"Cannot parse GitHub URL: {url}");
        return (parts[0], parts[1].Replace(".git", ""));
    }

    private static string DecodeBase64(string encoded)
    {
        var clean = encoded.Replace("\n", "").Replace("\r", "");
        var bytes = Convert.FromBase64String(clean);
        return Encoding.UTF8.GetString(bytes);
    }
}
