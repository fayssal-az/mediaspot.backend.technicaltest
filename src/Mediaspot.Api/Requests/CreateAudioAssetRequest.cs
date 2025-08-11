namespace Mediaspot.Api.DTOs;

public sealed record CreateAudioAssetRequest(
    string ExternalId,
    string Title,
    string? Description,
    string? Language,
    double DurationInSeconds,
    string FilePath,
    long FileSizeInBytes,
    int Bitrate,
    int SampleRate,
    string Channels
);
