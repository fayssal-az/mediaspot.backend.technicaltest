using Mediaspot.Domain.Assets;
using MediatR;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;

namespace Mediaspot.Application.TranscodeJobs.Commands.CreateAudio;

public sealed class CreateAudioTranscodeJobCommandHandler(
    ITranscodeJobRepository transcodeJobRepository,
    IAssetRepository assetRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CreateAudioTranscodeJobCommand, Guid>
{
    public async Task<Guid> Handle(CreateAudioTranscodeJobCommand request, CancellationToken cancellationToken)
    {
        // Validate asset exists
        var asset = await assetRepository.GetAsync(request.AssetId, cancellationToken);
        if (asset is null)
        {
            throw new KeyNotFoundException($"Asset with ID {request.AssetId} was not found.");
        }

        // Validate asset type is audio
        if (asset.GetType().Name != "AudioAsset")
        {
            throw new ArgumentException("Asset must be an audio asset for audio transcode jobs.");
        }


        // Create transcode job using constructor
        var transcodeJob = new TranscodeJob(
            request.AssetId,
            request.MediaFileId,
            request.Preset,
            AssetType.Audio
        );

        await transcodeJobRepository.AddAsync(transcodeJob, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return transcodeJob.Id;
    }


}
