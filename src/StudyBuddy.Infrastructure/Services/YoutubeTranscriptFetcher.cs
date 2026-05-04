using StudyBuddy.Application.Common.Interfaces;
using YoutubeExplode;
using YoutubeExplode.Videos.ClosedCaptions;

namespace StudyBuddy.Infrastructure.Services;

public class YoutubeTranscriptFetcher(YoutubeClient youtube) : IYoutubeTranscriptFetcher
{
    public async Task<string?> FetchTranscriptAsync(string youtubeUrl, CancellationToken cancellationToken = default)
    {
        var manifest = await youtube.Videos.ClosedCaptions.GetManifestAsync(youtubeUrl, cancellationToken);

        var trackInfo = manifest.GetByLanguage("en")
            ?? manifest.GetByLanguage("sv")
            ?? manifest.Tracks.FirstOrDefault();

        if (trackInfo is null)
            return null;

        var track = await youtube.Videos.ClosedCaptions.GetAsync(trackInfo, cancellationToken);
        return string.Join(" ", track.Captions.Select(c => c.Text));
    }
}
