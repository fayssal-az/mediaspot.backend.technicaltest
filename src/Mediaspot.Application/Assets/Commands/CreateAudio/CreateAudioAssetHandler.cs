using MediatR;
using Mediaspot.Application.Common;
using Mediaspot.Domain.Assets;

namespace Mediaspot.Application.Assets.Commands.CreateAudio;

public sealed class CreateAudioAssetHandler(IAssetRepository assetRepository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAudioAssetCommand, Guid>
{
    public async Task<Guid> Handle(CreateAudioAssetCommand request, CancellationToken cancellationToken)
    {
        var existingAsset = await assetRepository.GetByExternalIdAsync(request.ExternalId, cancellationToken);
        if (existingAsset is not null)
        {
            throw new InvalidOperationException($"Asset with external ID '{request.ExternalId}' already exists.");
        }

        var audioAsset = new AudioAsset(
            request.ExternalId,
            request.Title,
            request.Description,
            (int)request.DurationInSeconds,
            request.Bitrate,
            request.SampleRate,
            request.Channels
        );

        await assetRepository.AddAsync(audioAsset, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return audioAsset.Id;
    }
}
