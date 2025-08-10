using Mediaspot.Domain.Assets.Events;

namespace Mediaspot.Domain.Assets;

public sealed class VideoAsset : Asset
{
    // Video-specific properties
    public string Resolution { get; private set; }  // e.g., "1920x1080"
    public decimal FrameRate { get; private set; }  // e.g., 24, 30, 60
    public string Codec { get; private set; }  // e.g., "H.264", "H.265"

    protected VideoAsset() : base()
    {
        Resolution = string.Empty;
        Codec = string.Empty;
    }

    public VideoAsset(string externalId, string title, string? description,
                     int durationInSeconds, string resolution, decimal frameRate, string codec)
        : base(externalId, title, description)
    {
        if (string.IsNullOrWhiteSpace(resolution))
            throw new ArgumentException("Resolution cannot be empty", nameof(resolution));

        if (frameRate <= 0)
            throw new ArgumentException("FrameRate must be positive", nameof(frameRate));

        if (string.IsNullOrWhiteSpace(codec))
            throw new ArgumentException("Codec cannot be empty", nameof(codec));

        Duration = durationInSeconds;
        Resolution = resolution;
        FrameRate = frameRate;
        Codec = codec;
    }

    // Method to update video-specific metadata
    public void UpdateVideoMetadata(int durationInSeconds, string resolution, decimal frameRate, string codec)
    {
        if (string.IsNullOrWhiteSpace(resolution))
            throw new ArgumentException("Resolution cannot be empty", nameof(resolution));

        if (frameRate <= 0)
            throw new ArgumentException("FrameRate must be positive", nameof(frameRate));

        if (string.IsNullOrWhiteSpace(codec))
            throw new ArgumentException("Codec cannot be empty", nameof(codec));

        Duration = durationInSeconds;
        Resolution = resolution;
        FrameRate = frameRate;
        Codec = codec;
        UpdatedAt = DateTime.UtcNow;

        Raise(new MetadataUpdated(Id));
    }

    // Video-specific transcode validation
    public override bool ValidateTranscodePreset(string preset)
    {
        // Implement video-specific validation logic
        // For example, validate that the preset is applicable for video (e.g., 720p, 1080p, h264)
        return preset.StartsWith("video_") && !string.IsNullOrWhiteSpace(preset);
    }

    public override bool CanTranscodeTo(string preset)
    {
        // Check if this video asset can be transcoded to the given preset
        // Could check for resolution compatibility, codec support, etc.
        if (!ValidateTranscodePreset(preset))
            return false;

        // Example: Check if we're trying to upscale (which might not be allowed)
        if (preset.Contains("_4k") && !Resolution.Contains("3840") && !Resolution.Contains("4096"))
            return false;

        // Add more specific logic here as needed
        return true;
    }
}
