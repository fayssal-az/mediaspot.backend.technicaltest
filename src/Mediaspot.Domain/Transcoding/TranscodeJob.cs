using Mediaspot.Domain.Common;
using Mediaspot.Domain.Transcoding.Events;

namespace Mediaspot.Domain.Transcoding;

public enum TranscodeStatus { Pending, Running, Succeeded, Failed }
public enum AssetType { Audio, Video }

public sealed class TranscodeJob : AggregateRoot
{
    public Guid AssetId { get; private set; }
    public Guid MediaFileId { get; private set; }
    public string Preset { get; private set; }
    public TranscodeStatus Status { get; private set; }
    public AssetType AssetType { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private TranscodeJob() { AssetId = Guid.Empty; MediaFileId = Guid.Empty; Preset = string.Empty; }

    public TranscodeJob(Guid assetId, Guid mediaFileId, string preset, AssetType assetType)
    {
        if (assetId == Guid.Empty) throw new ArgumentException("AssetId cannot be empty", nameof(assetId));
        if (mediaFileId == Guid.Empty) throw new ArgumentException("MediaFileId cannot be empty", nameof(mediaFileId));
        if (string.IsNullOrWhiteSpace(preset)) throw new ArgumentException("Preset cannot be null or empty", nameof(preset));

        AssetId = assetId;
        MediaFileId = mediaFileId;
        Preset = preset;
        AssetType = assetType;
        Status = TranscodeStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void StartTranscoding()
    {
        if (Status != TranscodeStatus.Pending)
            throw new InvalidOperationException($"Cannot start transcode job. Current status is {Status}");

        Status = TranscodeStatus.Running;
        UpdatedAt = DateTime.UtcNow;
        Raise(new TranscodeJobStarted(Id, AssetId, DateTime.UtcNow));
    }

    public void CompleteTranscoding()
    {
        if (Status != TranscodeStatus.Running)
            throw new InvalidOperationException($"Cannot complete transcode job. Current status is {Status}");

        Status = TranscodeStatus.Succeeded;
        UpdatedAt = DateTime.UtcNow;
        Raise(new TranscodeJobCompleted(Id, AssetId, DateTime.UtcNow));
    }

    public void FailTranscoding(string errorMessage = "Transcoding failed")
    {
        if (Status != TranscodeStatus.Running)
            throw new InvalidOperationException($"Cannot fail transcode job. Current status is {Status}");

        Status = TranscodeStatus.Failed;
        ErrorMessage = errorMessage;
        UpdatedAt = DateTime.UtcNow;
        Raise(new TranscodeJobFailed(Id, AssetId, DateTime.UtcNow));
    }

    public bool IsAudioTranscode() => AssetType == AssetType.Audio;
    public bool IsVideoTranscode() => AssetType == AssetType.Video;

    // Legacy methods - marked obsolete to encourage proper domain methods
    [Obsolete("Use StartTranscoding() instead")]
    public void MarkRunning() => Status = TranscodeStatus.Running;

    [Obsolete("Use CompleteTranscoding() instead")]
    public void MarkSucceeded() => Status = TranscodeStatus.Succeeded;

    [Obsolete("Use FailTranscoding() instead")]
    public void MarkFailed() => Status = TranscodeStatus.Failed;
}