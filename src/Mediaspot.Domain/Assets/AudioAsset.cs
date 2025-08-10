using Mediaspot.Domain.Assets.Events;

namespace Mediaspot.Domain.Assets;

public sealed class AudioAsset : Asset
{
    // Audio-specific properties
    public int Bitrate { get; private set; }  // in kbps
    public int SampleRate { get; private set; }  // in Hz
    public string Channels { get; private set; }  // e.g., "Mono", "Stereo", "5.1"

    protected AudioAsset() : base()
    {
        Channels = string.Empty;
    }

    public AudioAsset(string externalId, string title, string? description,
                     int durationInSeconds, int bitrate, int sampleRate, string channels)
        : base(externalId, title, description)
    {
        if (bitrate <= 0)
            throw new ArgumentException("Bitrate must be positive", nameof(bitrate));

        if (sampleRate <= 0)
            throw new ArgumentException("SampleRate must be positive", nameof(sampleRate));

        if (string.IsNullOrWhiteSpace(channels))
            throw new ArgumentException("Channels cannot be empty", nameof(channels));

        Duration = durationInSeconds;
        Bitrate = bitrate;
        SampleRate = sampleRate;
        Channels = channels;
    }

    // Method to update audio-specific metadata
    public void UpdateAudioMetadata(int durationInSeconds, int bitrate, int sampleRate, string channels)
    {
        if (bitrate <= 0)
            throw new ArgumentException("Bitrate must be positive", nameof(bitrate));

        if (sampleRate <= 0)
            throw new ArgumentException("SampleRate must be positive", nameof(sampleRate));

        if (string.IsNullOrWhiteSpace(channels))
            throw new ArgumentException("Channels cannot be empty", nameof(channels));

        Duration = durationInSeconds;
        Bitrate = bitrate;
        SampleRate = sampleRate;
        Channels = channels;
        UpdatedAt = DateTime.UtcNow;

        Raise(new MetadataUpdated(Id));
    }

    // Audio-specific transcode validation
    public override bool ValidateTranscodePreset(string preset)
    {
        // Implement audio-specific validation logic
        // For example, validate that the preset is applicable for audio (e.g., mp3, aac, flac)
        return preset.StartsWith("audio_") && !string.IsNullOrWhiteSpace(preset);
    }

    public override bool CanTranscodeTo(string preset)
    {
        // Check if this audio asset can be transcoded to the given preset
        // Could check for compatibility, file size limitations, etc.
        if (!ValidateTranscodePreset(preset))
            return false;

        // Add more specific logic here as needed
        return true;
    }
}
