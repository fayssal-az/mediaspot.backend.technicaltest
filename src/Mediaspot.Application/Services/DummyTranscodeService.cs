using Mediaspot.Application.Common.Interfaces;
using Mediaspot.Domain.Assets;
using Mediaspot.Domain.Transcoding;

namespace Mediaspot.Infrastructure.Services;

public class DummyTranscodeService : ITranscodeService
{
    public async Task<bool> ProcessAudioTranscodeAsync(TranscodeJob job, Asset asset, CancellationToken cancellationToken)
    {
        // Simulate audio transcoding with a delay
        await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);

        // Simple success logic (90% success rate)
        return Random.Shared.Next(100) < 90;
    }

    public async Task<bool> ProcessVideoTranscodeAsync(TranscodeJob job, Asset asset, CancellationToken cancellationToken)
    {
        // Simulate video transcoding with a longer delay (video takes longer)
        await Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);

        // Simple success logic (80% success rate - video is more error-prone)
        return Random.Shared.Next(100) < 80;
    }
}
