using Mediaspot.Domain.Assets;

namespace Mediaspot.Domain.Transcoding;

public static class TranscodeJobFactory
{
    public static TranscodeJob CreateForAsset(Asset asset, Guid mediaFileId, string preset)
    {
        if (asset == null)
            throw new ArgumentNullException(nameof(asset));

        // Determine asset type
        AssetType assetType = asset switch
        {
            AudioAsset => AssetType.Audio,
            VideoAsset => AssetType.Video,
            _ => throw new ArgumentException($"Unsupported asset type: {asset.GetType().Name}")
        };

        // Validate the preset is appropriate for the asset type
        if (!asset.ValidateTranscodePreset(preset))
            throw new ArgumentException($"Preset '{preset}' is not valid for asset type {asset.GetType().Name}");

        // Check if transcoding is possible for this asset
        if (!asset.CanTranscodeTo(preset))
            throw new InvalidOperationException($"Asset {asset.Id} cannot be transcoded to preset '{preset}'");

       

        // Create and return the appropriate transcode job
        return new TranscodeJob(asset.Id, mediaFileId, preset, assetType);
    }
}
