using Mediaspot.Domain.Assets;
using MediatR;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;

namespace Mediaspot.Application.TranscodeJobs.Commands.CreateVideo;

public sealed class CreateVideoTranscodeJobCommandHandler(
    ITranscodeJobRepository transcodeJobRepository,
    IAssetRepository assetRepository,
    IUnitOfWork unitOfWork
) : IRequestHandler<CreateVideoTranscodeJobCommand, Guid>
{
    public async Task<Guid> Handle(CreateVideoTranscodeJobCommand request, CancellationToken cancellationToken)
    {
        // Validate asset exists
        var asset = await assetRepository.GetAsync(request.AssetId, cancellationToken);
        if (asset is null)
        {
            throw new KeyNotFoundException($"Asset with ID {request.AssetId} was not found.");
        }

        // Validate asset type is video
        if (asset.GetType().Name != "VideoAsset")
        {
            throw new ArgumentException("Asset must be a video asset for video transcode jobs.");
        }

        
        // Create transcode job using constructor
        var transcodeJob = new TranscodeJob(
            request.AssetId,
            request.MediaFileId,
            request.Preset,
            AssetType.Video
        );

        await transcodeJobRepository.AddAsync(transcodeJob, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return transcodeJob.Id;
    }


}
