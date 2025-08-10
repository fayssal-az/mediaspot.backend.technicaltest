using MediatR;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Assets;

namespace Mediaspot.Application.Assets.Commands.CreateVideo;

public sealed class CreateVideoAssetHandler(IAssetRepository assetRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateVideoAssetCommand, Guid>
{
    public async Task<Guid> Handle(CreateVideoAssetCommand request, CancellationToken cancellationToken)
    {
        var existingAsset = await assetRepository.GetByExternalIdAsync(request.ExternalId, cancellationToken);
        if (existingAsset is not null)
        {
            throw new InvalidOperationException($"Asset with external ID '{request.ExternalId}' already exists.");
        }

        var videoAsset = new VideoAsset(
            request.ExternalId,
            request.Title,
            request.Description,
            (int)request.DurationInSeconds,
            request.Resolution,
            (decimal)request.FrameRate,
            request.VideoCodec
        );

        await assetRepository.AddAsync(videoAsset, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return videoAsset.Id;
    }
}
