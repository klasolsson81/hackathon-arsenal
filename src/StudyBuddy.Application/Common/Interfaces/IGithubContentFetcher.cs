namespace StudyBuddy.Application.Common.Interfaces;

public interface IGithubContentFetcher
{
    /// <summary>
    /// Fetches README + root-level .md files from a GitHub repo URL.
    /// Returns concatenated text. Returns empty string if the repo has no markdown content.
    /// Throws on invalid URL, repo not found, or network errors.
    /// </summary>
    Task<string> FetchContentAsync(string repoUrl, CancellationToken cancellationToken = default);
}
