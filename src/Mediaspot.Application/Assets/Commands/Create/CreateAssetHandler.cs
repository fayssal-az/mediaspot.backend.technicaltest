using Mediaspot.Application.Common;
using Mediaspot.Domain.Assets;
using MediatR;

namespace Mediaspot.Application.Assets.Commands.Create;

public sealed class CreateAssetHandler(IAssetRepository repo, IUnitOfWork uow)
    : IRequestHandler<CreateAssetCommand, Guid>
{
    public async Task<Guid> Handle(CreateAssetCommand request, CancellationToken ct)
    {
        // Business rule: Enforce uniqueness of ExternalId
        var existing = await repo.GetByExternalIdAsync(request.ExternalId, ct);
        if (existing is not null)
            throw new InvalidOperationException($"Asset with ExternalId '{request.ExternalId}' already exists.");

        // Create the appropriate asset type (validation already ensured required properties exist)
        Asset asset = request.AssetType.ToLowerInvariant() switch
        {
            "video" => new VideoAsset(
                request.ExternalId,
                request.Title,
                request.Description,
                request.DurationInSeconds,
                request.Resolution!,  // Non-null assertion safe due to validation
                request.FrameRate!.Value,
                request.VideoCodec!
            ),
            "audio" => new AudioAsset(
                request.ExternalId,
                request.Title,
                request.Description,
                request.DurationInSeconds,
                request.Bitrate!.Value,
                request.SampleRate!.Value,
                request.Channels!
            ),
            _ => throw new ArgumentException($"Unsupported asset type: {request.AssetType}")
        };

        await repo.AddAsync(asset, ct);
        await uow.SaveChangesAsync(ct);
        return asset.Id;
    }
}
