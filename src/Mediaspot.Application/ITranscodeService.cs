using Mediaspot.Domain.Assets;
using Mediaspot.Domain.Transcoding;

namespace Mediaspot.Application.Common.Interfaces;

public interface ITranscodeService
{
    Task<bool> ProcessAudioTranscodeAsync(TranscodeJob job, Asset asset, CancellationToken cancellationToken);
    Task<bool> ProcessVideoTranscodeAsync(TranscodeJob job, Asset asset, CancellationToken cancellationToken);
}
