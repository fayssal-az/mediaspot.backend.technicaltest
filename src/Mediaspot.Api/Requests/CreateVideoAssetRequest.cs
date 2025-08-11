namespace Mediaspot.Api.DTOs;

public sealed record CreateVideoAssetRequest(
    string ExternalId,
    string Title,
    string? Description,
    string? Language,
    double DurationInSeconds,
    string FilePath,
    long FileSizeInBytes,
    string VideoCodec,
    string Resolution,
    double FrameRate
);
