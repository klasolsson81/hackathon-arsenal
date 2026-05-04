namespace StudyBuddy.Application.Common.Interfaces;

public interface IYoutubeTranscriptFetcher
{
    /// <summary>
    /// Returns the full transcript text, or null if the video has no captions.
    /// Throws on invalid URL or network errors.
    /// </summary>
    Task<string?> FetchTranscriptAsync(string youtubeUrl, CancellationToken cancellationToken = default);
}
