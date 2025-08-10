using Mediaspot.Application.Common;
using Mediaspot.Domain.Assets.Events;
using Mediaspot.Domain.Transcoding;
using MediatR;

namespace Mediaspot.Application.Events;

public sealed class TranscodeRequestedHandler(
    ITranscodeJobRepository repo,
    IAssetRepository assetRepository,
    IUnitOfWork uow)
    : INotificationHandler<TranscodeRequested>
{
    public async Task Handle(TranscodeRequested @event, CancellationToken ct)
    {
        // Load the asset for factory validation
        var asset = await assetRepository.GetAsync(@event.AssetId, ct);
        if (asset is null)
            throw new KeyNotFoundException($"Asset with ID {@event.AssetId} was not found");

        // Create transcode job using factory
        var job = TranscodeJobFactory.CreateForAsset(asset, @event.MediaFileId, @event.TargetPreset);
        await repo.AddAsync(job, ct);
        await uow.SaveChangesAsync(ct);
    }
}
