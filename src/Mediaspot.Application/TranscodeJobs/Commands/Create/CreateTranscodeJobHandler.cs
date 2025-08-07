using Mediaspot.Application.Common;
using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.TranscodeJobs.Commands.Create;

public sealed class CreateTranscodeJobHandler(
    ITranscodeJobRepository transcodeJobRepository,
    IAssetRepository assetRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateTranscodeJobCommand, Guid>
{
    public async Task<Guid> Handle(CreateTranscodeJobCommand request, CancellationToken cancellationToken)
    {
        // Validate asset exists
        var asset = await assetRepository.GetAsync(request.AssetId, cancellationToken);
        if (asset is null)
            throw new KeyNotFoundException($"Asset with ID {request.AssetId} was not found");

        // Create transcode job
        var transcodeJob = new TranscodeJob(request.AssetId, request.MediaFileId, request.Preset);

        await transcodeJobRepository.AddAsync(transcodeJob, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return transcodeJob.Id;
    }
}
